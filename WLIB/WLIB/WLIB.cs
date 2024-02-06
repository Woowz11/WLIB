/*
[*==========================================================================================================*]
[|								WLIB modification for People Playground										|]
[|								   By Woowz11	License: BY-NC-ND 4.0										|]
[*==========================================================================================================*]
*/

#region Using
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Newtonsoft.Json;
using JetBrains.Annotations;
#endregion

namespace WLIB{
	public class Base{
		private static void InstallWLIB(){
			WL.UpdateDictionaryMods();
		}
		
		public static void OnLoad() /*При загрузке модификации*/
		{
			
		}
		
        public static void Main() /*При открытии мира*/
        {
			InstallWLIB();
			WL.InstallModification();
		}
		
		public static void OnUnload() /*При выгрузке модификации*/
		{
			
		}
	}
}