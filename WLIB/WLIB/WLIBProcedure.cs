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
	public class WP_Value{
		public string val_string = "";
		public float val_float = 0;
		public int val_int = 0;
		public bool val_bool = false;
		public Vector2 val_vector2 = Vector2.zero;
		public Vector3 val_vector3 = Vector3.zero;
		public Vector4 val_vector4 = Vector4.zero;
		public WP_Value[] val_array;
		public WLP.ProcedureValType TypeArray = WLP.ProcedureValType.None;
		
		public WLP.ProcedureValType Type = WLP.ProcedureValType.None;
		
		public bool SetType(WLP.ProcedureValType typ, string val){
			bool hastype = false;
			switch(typ){
				case WLP.ProcedureValType.String:
					this.val_string = val; hastype = true; break;
				case WLP.ProcedureValType.Int:
					this.val_int = val.ToInt(); hastype = true; break;
				case WLP.ProcedureValType.Float:
					this.val_float = val.ToFloat(); hastype = true; break;
				case WLP.ProcedureValType.Bool:
					this.val_bool = val.ToBool(); hastype = true; break;
				case WLP.ProcedureValType.Vector2:
					this.val_vector2 = val.ToVector2(); hastype = true; break;
				case WLP.ProcedureValType.Vector3:
					this.val_vector3 = val.ToVector3(); hastype = true; break;
				case WLP.ProcedureValType.Vector4:
					this.val_vector4 = val.ToVector4(); hastype = true; break;
			}
			this.Type = typ;
			return hastype;
		}
		
		public bool SetType(string typ, string val){
			return this.SetType(typ.ToValType(),val);
		}
		
		public WP_Value(){}
		
		public WP_Value(float i){
			this.val_float = i;
			this.Type = WLP.ProcedureValType.Float;
		}
		
		public WP_Value(int i){
			this.val_int = i;
			this.Type = WLP.ProcedureValType.Int;
		}
		
		public WP_Value(bool b){
			this.val_bool = b;
			this.Type = WLP.ProcedureValType.Bool;
		}
		
		public WP_Value(string s){
			this.val_string = s;
			this.Type = WLP.ProcedureValType.String;
		}
		
		public WP_Value(Vector2 v){
			this.val_vector2 = v;
			this.Type = WLP.ProcedureValType.Vector2;
		}
		
		public WP_Value(Vector3 v){
			this.val_vector3 = v;
			this.Type = WLP.ProcedureValType.Vector3;
		}
		
		public WP_Value(Vector4 v){
			this.val_vector4 = v;
			this.Type = WLP.ProcedureValType.Vector4;
		}
		
		public WP_Value(WP_Value[] a, WLP.ProcedureValType t){
			this.val_array = a;
			this.TypeArray = t;
			this.Type = WLP.ProcedureValType.Array;
		}
	}

	public static class WLP{
		
		public enum ProcedureValType{None,Float,Int,Bool,String,Vector2,Vector3,Vector4,Array}
		public static ProcedureValType ToValType(this string s){
			ProcedureValType result = ProcedureValType.None;
			s = s.ToLower();
			switch(s){
				case "string":
					result = ProcedureValType.String; break;
				case "int":
					result = ProcedureValType.Int; break;
				case "float":
					result = ProcedureValType.Float; break;
				case "vector2":
					result = ProcedureValType.Vector2; break;
				case "vector3":
					result = ProcedureValType.Vector3; break;
				case "vector4":
					result = ProcedureValType.Vector4; break;
				case "bool":
					result = ProcedureValType.Bool; break;
				case "array":
					result = ProcedureValType.Array; break;
			}
			return result;
		}
		
		#region FUNCTIONS
		
		public static WP_Value P_Test(object val = null,object val2 = null,object val3 = null,object val4 = null,object val5 = null,object val6 = null,object val7 = null,object val8 = null,object val9 = null,object val10 = null,object val11 = null,object val12 = null,object val13 = null,object val14 = null,object val15 = null,object val16 = null){
			return new WP_Value(1000);
		}
		
		#endregion
		
		public static Dictionary<string,Func<object,object,object,object,object,object,object,object,object,object,object,object,object,object,object,object,WP_Value>> Functions = new Dictionary<string,Func<object,object,object,object,object,object,object,object,object,object,object,object,object,object,object,object,WP_Value>>() {
			["Test"] = P_Test
			
		};
		
		public static Dictionary<string,WP_Value> Statics = new Dictionary<string,WP_Value>() {
			["Math.PI"] = new WP_Value(3.1415926535897931f),
			["Math.E"] = new WP_Value(2.7182818284590451f),
			
			["Game.Version"] = new WP_Value(WL.GameVersion),
			["Game.ID"] = new WP_Value(WL.GameID),
			["Game.Path"] = new WP_Value(WL.PathDataGame),
			["Game.PathData"] = new WP_Value(WL.PathData),
			["Game.PathSteam"] = new WP_Value(WL.PathDataSteam),
			["Game.PathMods"] = new WP_Value(WL.PathDataMods),
			["Game.PathSteamMods"] = new WP_Value(WL.PathDataSteamMods)
		};
		
		/*Выполнить функцию*/
		public static WP_Value func(string info,object val = null,object val2 = null,object val3 = null,object val4 = null,object val5 = null,object val6 = null,object val7 = null,object val8 = null,object val9 = null,object val10 = null,object val11 = null,object val12 = null,object val13 = null,object val14 = null,object val15 = null,object val16 = null){
			Func<object,object,object,object,object,object,object,object,object,object,object,object,object,object,object,object,WP_Value> act = Functions[info];
			return act(val,val2,val3,val4,val5,val6,val7,val8,val9,val10,val11,val12,val13,val14,val15,val16);
		}
		
		/*Выполнить процедуру!!!*/
		public static T Run<T>(this WPROCEDURE proc){
			//public T result;
			
			WL.Print(func("Test",10).val_int);
			
			return default(T);
		}
	
		/*Скомпилировать полностью префаб*/
		public static GameObject RunPrefab(this WPREFAB pref){
			return pref.Procedure.Run<GameObject>();
		}
		
		/*Получить данные о записанной переменной*/
		public static string[] GetValueP(string s){
			string name = "";
			string type = "";
			string val = "";
			bool HasError = false;
			
			return (HasError?new string[]{}:new string[]{type,name,val});
		}
		
		/*Проверяет, является ли строка переменной*/
		public static bool ItsValue(string s){
			string[] s_ = GetValueP(s);
			bool result = (s_.Length>0?true:false);	
			return result;
		}
		
		public static bool ItsFunction(string s){
			return true;
		}
		
		/*Проверить процедуру на ошибки*/
		public static bool CheckErrors(this WPROCEDURE proc, bool ItsPrefab = false){
			bool HasReturn = false;
			string ReturnType = "";
			bool HasError = false;
			Dictionary<string,WP_Value> Values = new Dictionary<string,WP_Value>();
			
			int line = 0;
			foreach(string c in proc.Code){
				line++;
				if (ItsValue(c)){ string[] valdat = GetValueP(c);
					WP_Value val = new WP_Value();
					bool val_NoHasError = val.SetType(valdat[0],valdat[2]);
					if(val_NoHasError){ Values.Add(valdat[1],val); }
					WL.Print("ADD VALUE "+c);
				}else if(ItsFunction(c)){
					WL.Print("ADD FUNCTION "+c);
				}else{
					HasError = true;
					WLC.Error("An incomprehensible construction ["+c+"] is written!",proc.Path,line);
				}
			}
			
			proc.HasReturn = HasReturn;
			proc.ReturnType = ReturnType;
			return HasError;
		}
	
	}
}