using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PhoneNumbers;
using System;
using System.Collections.Generic;
//using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Vale.Employer.Common;
using Vale.Employer.Dtos.Requests;
using Vale.Employer.Dtos.Responses;
using Vale.Employer.Entities;
using Vale.Employer.Events;
using Vale.Employer.Helpers;
using Vale.Employer.Interfaces;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.EventBus.Local;
using Volo.Abp.Guids;
using Volo.Abp.Identity;
using static Volo.Abp.Identity.Settings.IdentitySettingNames;

namespace Vale.Employer.Appservices
{
    public class EmployerAppService : ApplicationService, IEmployerAppService, ITransientDependency
    {
        private readonly IRepository<PartnerCompany, Guid> _companyRepo;
        private readonly IdentityUserManager _identityUserManager;
        private readonly ILocalEventBus _localEventBus;
        private readonly IIdentityUserRepository _identityUserRepository;



        public EmployerAppService(IRepository<PartnerCompany, Guid> companyRepo, IdentityUserManager identityUser, 
            ILocalEventBus localEventBus, IIdentityUserRepository identityUserRepository)
        {
            _companyRepo = companyRepo;
            _identityUserManager = identityUser;
            _localEventBus = localEventBus;
            _identityUserRepository = identityUserRepository;
        }
        public async Task<PortalAccountResponseDto> CreatePortalAccountAsync(CreatePortalAccountDto input)
        {
            var tempPassword = GenerateTempPassword();
            var identityUser = await CreateIdentityUserAsync(input, tempPassword);

            var company = await CreatePartnerCompanyAsync(input, identityUser.Id);

            await _localEventBus.PublishAsync(new PortalAccountCreatedEvent
            {
                CompanyName = company.CompanyName,
                HrEmail = company.ContactEmail,
                TempPassword = tempPassword
            });

            return await MapToResponseDtoAsync(company);
        }

        private async Task<IdentityUser> CreateIdentityUserAsync(CreatePortalAccountDto input, string tempPassword)
        {
            var identityUser = new IdentityUser(GuidGenerator.Create(), input.ContactEmail, input.ContactEmail);
            identityUser.SetShouldChangePasswordOnNextLogin(true);

            var result = await _identityUserManager.CreateAsync(identityUser, tempPassword);
            if (!result.Succeeded)
            {
                if (result.Errors.Any(e => e.Code is "DuplicateEmail" or "DuplicateUserName"))
                {
                    throw new UserFriendlyException("An account with this email already exists.");
                }

                throw new UserFriendlyException(result.Errors.Select(e => e.Description).JoinAsString(", "));
            }

            await _identityUserManager.AddToRoleAsync(identityUser, "Employer");
            return identityUser;
        }

        private async Task<PartnerCompany> CreatePartnerCompanyAsync(CreatePortalAccountDto input, Guid identityUserId)
        {
            var companyCode = CompanyCodeGenerator.Generate(input.CompanyName);
            var normalizedPhone = NormalizePhoneNumber(input.ContactNumber);

            var company = PartnerCompany.Onboard(
                GuidGenerator.Create(),
                companyCode,
                input.CompanyName,
                input.ContactEmail,
                input.ContactName,
                input.ContactNumber,
                input.CompanyDomains,
                input.Industry,
                input.CompanySize,
                input.Branches);

            company.LinkIdentityUser(identityUserId);

            try
            {
                await _companyRepo.InsertAsync(company);
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException?.Message.Contains("IX_PartnerCompanies_CompanyName") == true)
                {
                    throw new UserFriendlyException("A company with this name already exists.");
                }
                if (ex.InnerException?.Message.Contains("IX_PartnerCompanies_ContactNumber") == true)
                {
                    throw new UserFriendlyException("This phone number is already registered.");
                }

                throw;
            }

            return company;
        }

        private async Task<PortalAccountResponseDto> MapToResponseDtoAsync(PartnerCompany company)
        {
            IdentityUser? creator = company.CreatorId.HasValue
                ? await _identityUserRepository.FindAsync(company.CreatorId.Value)
                : null;

            IdentityUser? reviewer = company.ReviewedByUserId.HasValue
                ? await _identityUserRepository.FindAsync(company.ReviewedByUserId.Value)
                : null;

            return new PortalAccountResponseDto
            {
                CompanyId = company.Id,
                CompanyCode = company.CompanyCode,
                CompanyName = company.CompanyName,
                ContactEmail = company.ContactEmail,
                ContactName = company.ContactName,
                ContactNumber = company.ContactNumber,
                CompanyDomains = company.CompanyDomains,
                Industry = company.Industry,
                CompanySize = company.CompanySize,
                Branches = company.Branches,
                Status = company.OnboardingStatus.ToString(),
                ApprovalStatus = company.ApprovalStatus.ToString(),
                CreatedByName = ResolveDisplayName(creator),
                ReviewedByName = ResolveDisplayName(reviewer),
                CreatedAt = company.CreationTime
            };
        }
        private static string? ResolveDisplayName(IdentityUser? user)
        {
            if (user is null) return null;

            var fullName = $"{user.Name} {user.Surname}".Trim();
            return string.IsNullOrWhiteSpace(fullName) ? user.UserName : fullName;
        }
        private static string GenerateTempPassword()
        {
            const string upper = "ABCDEFGHJKLMNPQRSTUVWXYZ";
            const string lower = "abcdefghijkmnpqrstuvwxyz";
            const string digits = "23456789";
            const string special = "!@#$%";

            var rng = RandomNumberGenerator.Create();
            var all = upper + lower + digits + special;

            var chars = new char[12];
            var bytes = new byte[12];
            rng.GetBytes(bytes);

            // ensure at least one of each required category, then fill the rest randomly
            chars[0] = upper[bytes[0] % upper.Length];
            chars[1] = lower[bytes[1] % lower.Length];
            chars[2] = digits[bytes[2] % digits.Length];
            chars[3] = special[bytes[3] % special.Length];

            for (int i = 4; i < chars.Length; i++)
            {
                chars[i] = all[bytes[i] % all.Length];
            }

            return new string(chars.OrderBy(_ => Guid.NewGuid()).ToArray()); // shuffle so fixed positions aren't predictable
        }

        private static string NormalizePhoneNumber(string phone)
        {
            var phoneUtil = PhoneNumberUtil.GetInstance();
            var parsed = phoneUtil.Parse(phone, "NG");
            return phoneUtil.Format(parsed, PhoneNumberFormat.E164);
        }
    }
}
