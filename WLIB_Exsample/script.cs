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

using WLIB;
#endregion

namespace WLIBExsample{
	public class Base{
		public static void OnLoad()
		{
			WL.InstallModification();
		}
		
        public static void Main()
        {
			WL.Print("TEST MESSAGE FROM WLIB EXSAMPLE!");
		}
	}
}