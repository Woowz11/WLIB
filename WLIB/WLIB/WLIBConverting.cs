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
		
		/*Выполнить процедуру!!!*/
		public static object Run(this WPROCEDURE proc, bool ThatPrefab = false){
			return null;
		}
		
		public static void SetValue<T>(object obj, string name, T val){
			string typ = typeof(T).Name;
			if(typ=="String"){
				if((string)(object)val!=":EMPTY:"){
					var propertyInfo=obj.GetType().GetField(name);
					if(propertyInfo==null){WLC.Error("I can't apply the ["+name+"] variable because it doesn't exist!"); return;}
					propertyInfo.SetValue(obj,(string)(object)val);
				}
			}else if(typ=="Single")
			{
				if((float)(object)val!=WL.EmptyNumber){
					var propertyInfo=obj.GetType().GetField(name);
					if(propertyInfo==null){WLC.Error("I can't apply the ["+name+"] variable because it doesn't exist!"); return;}
					propertyInfo.SetValue(obj,(float)(object)val);
				}
			}else if(typ=="Nullable`1")
			{
				if((bool?)(object)val!=null){
					var propertyInfo=obj.GetType().GetField(name);
					if(propertyInfo==null){WLC.Error("I can't apply the ["+name+"] variable because it doesn't exist!"); return;}
					propertyInfo.SetValue(obj,(bool)(object)val);
				}
			}else{
				WLC.Error("It is not possible to load a variable of type ["+typ+"] yet!");
			}
		}
		
		public static string GetValue(this WLIBData data, string name){
			return data.GetString(name);
		}
		
		public static void c_WITEM(WLIBData data){
			WITEM witem = new WITEM();
			SetValue<string>(witem,"Mod",data.Mod);
			SetValue<string>(witem,"Name",data.GetValue("name"));
			SetValue<string>(witem,"Description",data.GetValue("description"));
			SetValue<string>(witem,"Category",data.GetValue("category"));
			SetValue<string>(witem,"GameID",data.GetValue("id"));
			SetValue<string>(witem,"Object",data.GetValue("object"));
			SetValue<string>(witem,"Icon",data.GetValue("icon"));
			
			WLC.Elements_WITEM.Add(witem.Mod+":"+witem.ID,witem);
		}
		
		public static void c_WSPRITE(string path, WLIBModification mod){
			string pngname = path.GetFileName();
			string path_ = path.Combine("..")+"\\"+pngname+".wsprite";
			bool dataexsist = WL.HasFile(path_);
			WLIBData data = (dataexsist?path_.ToWLIBData(mod):null);
			WSPRITE wsprite = new WSPRITE();
			SetValue<string>(wsprite,"Mod",mod.ID);
			path = path.Replace(WL.PathDataMods+"\\","");
			path = path.Replace(WL.PathDataSteamMods+"\\","");
			var paths = path.Split('\\').ToList();
			if (paths.Any())
			{
				paths.RemoveAt(0);
			}
			path = string.Join("\\", paths);
			path = path.Replace("\\","/");
			SetValue<string>(wsprite,"Path",path);
			SetValue<float>(wsprite,"Size",(dataexsist?data.GetFloat("Size"):WL.EmptyNumber));
			SetValue<bool?>(wsprite,"Pixelated",(dataexsist?data.GetBool("Pixelated"):null));

			WLC.Resources_Sprites.Add(wsprite.ID,wsprite);
		}
		
	}
}