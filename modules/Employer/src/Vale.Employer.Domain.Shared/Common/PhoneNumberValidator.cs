using PhoneNumbers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vale.Employer.Common
{
    public class PhoneNumberValidator : ValidationAttribute
    {
        private static readonly PhoneNumberUtil _phoneUtil = PhoneNumberUtil.GetInstance();

        protected override ValidationResult? IsValid(object? value, ValidationContext context)
        {
            if (value is not string phone || string.IsNullOrWhiteSpace(phone))
            {
                return new ValidationResult("Phone number is required.");
            }

            try
            {
                var parsed = _phoneUtil.Parse(phone, "NG");

                if (!_phoneUtil.IsValidNumber(parsed))
                {
                    return new ValidationResult($"'{phone}' is not a valid phone number.");
                }

                if (_phoneUtil.GetNumberType(parsed) != PhoneNumberType.MOBILE)
                {
                    return new ValidationResult($"'{phone}' is not a mobile number.");
                }

                return ValidationResult.Success;
            }
            catch (NumberParseException)
            {
                return new ValidationResult($"'{phone}' is not a valid phone number.");
            }
        }
    }
}
