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
using WLIB;
#endregion

namespace WLIB{
	public static class WLCC{
		
		public static void SetValue(object obj, string name, string val){
			if(val!=":EMPTY:"){
				var propertyInfo=obj.GetType().GetField(name);
				if(propertyInfo==null){WLC.Error("I can't apply the ["+name+"] variable because it doesn't exist!"); return;}
				propertyInfo.SetValue(obj,val);
			}
		}
		
		public static string GetValue(this WLIBData data, string name){
			return data.GetString(name);
		}
		
		public static void c_WITEM(WLIBData data){
			WITEM witem = new WITEM();
			SetValue(witem,"Mod",data.Mod);
			SetValue(witem,"Name",data.GetValue("name"));
			SetValue(witem,"Description",data.GetValue("description"));
			SetValue(witem,"Category",data.GetValue("category"));
			SetValue(witem,"GameID",data.GetValue("id"));
			SetValue(witem,"Object",data.GetValue("object"));
			SetValue(witem,"Icon",data.GetValue("icon"));
			
			WLC.Elements_WITEM.Add(witem.Mod+":"+witem.ID,witem);
		}
		
		public static void c_WSPRITE(string path, WLIBModification mod){
			WSPRITE wsprite = new WSPRITE();
			SetValue(wsprite,"Mod",mod.ID);
			path = path.Replace(WL.PathDataMods+"\\","");
			path = path.Replace(WL.PathDataSteamMods+"\\","");
			var paths = path.Split('\\').ToList();
			if (paths.Any())
			{
				paths.RemoveAt(0);
			}
			path = string.Join("\\", paths);
			path = path.Replace("\\","/");
			SetValue(wsprite,"Path",path);
			SetValue(wsprite,"Size",":EMPTY:");
			SetValue(wsprite,"Pixelated",":EMPTY:");

			WLC.Resources_Sprites.Add(wsprite.ID,wsprite);
		}
		
	}
}