


namespace Acds.Core.CommonHelper
{
	using Microsoft.AspNetCore.Mvc.Rendering;
	using System;
	using System.Collections.Generic;
	using System.ComponentModel;
	using System.Data;
	using System.Linq;
	using System.Reflection;
	public static class EnumExtensions
	{
		public static T GetAttribute<T>(this Enum value) where T : Attribute
		{
			var type = value.GetType();
			var memberInfo = type.GetMember(value.ToString());
			var attributes = memberInfo[0].GetCustomAttributes(typeof(T), false);
			return (T)attributes[0];
		}

		// This method creates a specific call to the above method, requesting the
		// Description MetaData attribute.
		public static string ToName(this Enum value)
		{
			var attribute = value.GetAttribute<DescriptionAttribute>();
			return attribute == null ? value.ToString() : attribute.Description;
		}

		public static string GetDescription(this Enum en)
		{
			Type type = en.GetType();

			FieldInfo fi = en.GetType().GetField(en.ToString());

			DescriptionAttribute[] attributes =
				(DescriptionAttribute[])fi.GetCustomAttributes(
				typeof(DescriptionAttribute),
				false);

			if (attributes != null &&
				attributes.Length > 0)
				return attributes[0].Description;
			else
				return en.ToString();


			// return en.ToString();
		}

		public static Dictionary<int, string> GetEnumList<T>()
		{
			//  var dict = new EnumDescripionDictionary<T>();
			Type enumType = typeof(T);
			if (!enumType.IsEnum)
				throw new Exception("Type parameter should be of enum type");

			return Enum.GetValues(enumType).Cast<int>()
					   .ToDictionary(v => v, v => Enum.GetName(enumType, v));
		}

		public static List<SelectListItem> GetSelectListItems<T>() where T : Enum
		{
			return Enum.GetValues(typeof(T))
				.Cast<T>()
				.Select(e => new SelectListItem
				{
					Value = Convert.ToInt32(e).ToString(),
					Text = GetDescription(e)
				})
				.ToList();
		}

		public static T ToType<T>(this DataRow row) where T : new()
		{
			T obj = new T();
			var props = TypeDescriptor.GetProperties(obj);
			foreach (PropertyDescriptor prop in props)
			{
				if (row.Table.Columns.IndexOf(prop.Name) >= 0
					&& row[prop.Name].GetType() == prop.PropertyType)
				{
					prop.SetValue(obj, row[prop.Name]);
				}
			}
			return obj;
		}

		//public static IDictionary<int, string> GetEnumList<K>() where K : Enum
		//{
		//    var mydic = new Dictionary<int, string>();
		//    foreach (var foo in Enum.GetValues(typeof(K)))
		//    {
		//        mydic.Add((int)foo, GetDescription((K)foo));
		//    }

		//    return mydic;
		//}
	}

}
