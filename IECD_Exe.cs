using System;
using System.Globalization;
using OutSystems.HubEdition.RuntimePlatform;

namespace OutSystems.NssIECD_Exe {

	public class CssIECD_Exe: IssIECD_Exe {

		/// <summary>
		/// 
		/// </summary>
		/// <param name="ssValue"></param>
		/// <param name="ssFormattedValue"></param>
		public void MssFormatDecimalText(string ssValue, out string ssFormattedValue) {
			
            ssFormattedValue = "";
            // TODO: Write implementation for action

            try
            {
                // Null / empty value
                if (string.IsNullOrWhiteSpace(ssValue))
                {
                    ssFormattedValue = "";
                    return;
                }

                // Remove leading/trailing spaces
                string text = ssValue.Trim();
                decimal decimalValue;

                if (!decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out decimalValue))
                {
                    // Non-numeric value
                    // Example: abc, 24/4, etc.
                    ssFormattedValue = text;
                    return;
                }

                // If value is a whole number
                // Example:
                // 99.00000000 -> 99
                // 250.00000000 -> 250
                if (decimalValue % 1 == 0)
                {
                    ssFormattedValue = decimalValue.ToString("0", CultureInfo.InvariantCulture);
                    return;
                }

                // Find decimal point from ORIGINAL text
                int decimalPoint = text.IndexOf('.');
                // Safety check
                if (decimalPoint < 0)
                {
                    ssFormattedValue = text;
                    return;
                }

                // Separate integer and decimal parts
                string integerPart = text.Substring(0, decimalPoint);
                string decimalPart = text.Substring(decimalPoint + 1);

                // Remove trailing zeros
                decimalPart = decimalPart.TrimEnd('0');

                // If nothing remains after removing zeros
                if (decimalPart.Length == 0)
                {
                    ssFormattedValue = integerPart;
                    return;
                }

                // Add exactly ONE zero
                ssFormattedValue = integerPart + "." + decimalPart + "0";
            }
            catch (Exception ex)
            {
                // Log the exception
                GenericExtendedActions.LogMessage(AppInfo.GetAppInfo().OsContext, ex.ToString(), "FormatDecimalText");
                // Return original value so application does not break
                ssFormattedValue = ssValue ?? "";
            }
        } // MssFormatDecimalText
    } // CssIECD_Exe
} // OutSystems.NssIECD_Exe

