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
		
		public static int ToInt(this string s){
			int number;
			if (int.TryParse(s, out number))
			{
				return number;
			}
			else
			{
				WLC.Error("Failed to convert string ["+s+"] to Int!");
				return WL.ErrorNumber;
			}
		}
		
		public static float ToFloat(this string s){
			float number;
			if (float.TryParse(s, out number))
			{
				return number;
			}
			else
			{
				WLC.Error("Failed to convert string ["+s+"] to Float!");
				return WL.ErrorNumber;
			}
		}
		
		public static bool ToBool(this string s){
			s = s.ToLower();
			if(WLC.StringBoolTrue.Contains(s)){return true;}
			else if(WLC.StringBoolFalse.Contains(s)){return false;}else{
				WLC.Error("Failed to convert string ["+s+"] to Boolean!");
			}
			return false;
		}
		
		public static Vector2 ToVector2(this string s){
			return Vector2.zero; /*Доделать!!!*/
		}
		
		public static Vector3 ToVector3(this string s){
			return Vector3.zero; /*Доделать!!!*/
		}
		
		public static Vector4 ToVector4(this string s){
			return Vector4.zero; /*Доделать!!!*/
		}
		
		public static void SetValue<T>(object obj, string name, T val){
			string typ = typeof(T).Name;
			if(typ=="String"){
				if((string)(object)val!=":EMPTY:"){
					var propertyInfo=obj.GetType().GetField(name);
					if(propertyInfo==null){WLC.Error("Can't apply the ["+name+"] variable because it doesn't exist!"); return;}
					propertyInfo.SetValue(obj,(string)(object)val);
				}
			}else if(typ=="Single")
			{
				if((float)(object)val!=WL.EmptyNumber){
					var propertyInfo=obj.GetType().GetField(name);
					if(propertyInfo==null){WLC.Error("Can't apply the ["+name+"] variable because it doesn't exist!"); return;}
					propertyInfo.SetValue(obj,(float)(object)val);
				}
			}else if(typ=="Nullable`1")
			{
				if((bool?)(object)val!=null){
					var propertyInfo=obj.GetType().GetField(name);
					if(propertyInfo==null){WLC.Error("Can't apply the ["+name+"] variable because it doesn't exist!"); return;}
					propertyInfo.SetValue(obj,(bool)(object)val);
				}
			}else{
				WLC.Error("It is not possible to load a variable of type ["+typ+"] yet!");
			}
		}
		
		public static string GetValue(this WLIBData data, string name){
			return data.GetString(name);
		}
		
		public static void c_WPREFAB(WPROCEDURE data){
			WPREFAB pref = new WPREFAB();
			pref.Procedure = data;
			pref.FileName = data.Name;
			pref.Mod = data.Mod;
			
			WLC.Elements_WPREFABS.Add(pref.ID, pref);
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