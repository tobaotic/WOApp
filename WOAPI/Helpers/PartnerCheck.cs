using System.Reflection;
using WOAPI.Interfaces;
using WOAPI.Models;
using WOAPI.Repositories;


namespace WOAPI.Helpers
{
	public static class PartnerCheck
	{

		public static string IsPartnerValidBeforeSaveAsync(Partner partner) { 
		
			
			if (partner == null) {
				return "Partner is empty.";
			}

			if (partner.FirstName.Length < 2 || partner.FirstName.Length > 255)
			{
				return "Invalid First name.";
			}

			if (!IsAlphanumeric(partner.FirstName, true)) {
				return "Invalid character in First name.";
			}

			if (partner.LastName.Length < 2 || partner.LastName.Length > 255)
			{
				return "Invalid Last name.";
			}

			if (!IsAlphanumeric(partner.LastName, true))
			{
				return "Invalid character in Last name.";
			}

			// Check if partner number is 20 chars length
			if (!IsExactly20Digits(partner.PartnerNumber))
			{
				return "Partner Number is wrong.";
			}

			// Check if external code is only alpha numeric
			if (!string.IsNullOrEmpty(partner.ExternalCode) && !IsAlphanumeric(partner.ExternalCode))
			{
				return "Invalid character in External Code.";
			}

			// Check Croatian OIB if presented
			if (!string.IsNullOrEmpty(partner.CroatianPIN) && !IsValidCroatianOIB(oib: partner.CroatianPIN) ){
				return "OIB is wrong.";
			}

			if (partner.PartnerTypeId != 1 && partner.PartnerTypeId != 2)
			{
				return "Partner Type is wrong.";
			}

			// Check gender entry
			string[] validGenders = { "F", "M", "N" };

			if (!validGenders.Contains(partner.Gender))
			{
				return "Gender is wrong.";
			}

			return string.Empty;

		}


		/// <summary>
		/// Validates if string is exactly 20 chars and all numbers)
		/// </summary>
		/// <param name="pn">The PartnerNumber string to validate</param>
		/// <returns>True if the string is valid, otherwise false</returns>
		private static bool IsExactly20Digits(string pn)
		{
			return !string.IsNullOrEmpty(pn) &&
				   pn.Length == 20 &&
				   pn.All(char.IsDigit);
		}



		/// <summary>
		/// Validates a Croatian OIB (Personal Identification Number)
		/// </summary>
		/// <param name="oib">The OIB string to validate</param>
		/// <returns>True if the OIB is valid, otherwise false</returns>
		private static bool IsValidCroatianOIB(string oib)
		{
			// Basic null/empty check
			if (string.IsNullOrWhiteSpace(oib))
				return false;

			// Remove any spaces or dashes
			oib = oib.Trim().Replace(" ", "").Replace("-", "");

			// OIB must be exactly 11 digits
			if (oib.Length != 11 || !oib.All(char.IsDigit))
				return false;

			// ISO 7064 MOD 11,10 algorithm
			int remainder = 10;
			for (int i = 0; i < 10; i++)
			{
				int digit = oib[i] - '0'; // Convert char to int
				remainder = (remainder + digit) % 10;
				if (remainder == 0)
					remainder = 10;
				remainder = (remainder * 2) % 11;
			}

			int checkDigit = (11 - remainder) % 10;
			int lastDigit = oib[10] - '0';

			return checkDigit == lastDigit;
		}


		/// <summary>
		/// Check for alpha numeric character only in input string
		/// </summary>
		/// <param name="input">The string to validate</param>
		/// <returns>True if the input is valid</returns>
		private static bool IsAlphanumeric(string input, bool allowSpaces = false)
		{
			if (string.IsNullOrEmpty(input))
				return false;

			if (allowSpaces)
			{
				return input.All(c => char.IsLetterOrDigit(c) || c == ' ');
			}

			return input.All(c => char.IsLetterOrDigit(c));
		}
	}
}