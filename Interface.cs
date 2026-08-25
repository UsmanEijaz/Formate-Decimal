using System;
using System.Collections;
using System.Data;
using OutSystems.HubEdition.RuntimePlatform;

namespace OutSystems.NssIECD_Exe {

	public interface IssIECD_Exe {

		/// <summary>
		/// 
		/// </summary>
		/// <param name="ssValue"></param>
		/// <param name="ssFormattedValue"></param>
		void MssFormatDecimalText(string ssValue, out string ssFormattedValue);

	} // IssIECD_Exe

} // OutSystems.NssIECD_Exe
