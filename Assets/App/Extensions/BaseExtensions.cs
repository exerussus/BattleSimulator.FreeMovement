using System.Collections.Generic;
using UnityEngine;

namespace App.Extensions
{
    public static class BaseExtensions
    {
        public static bool IsNullOrEmpty<T>(this T[] array)
        {
            return array is not { Length: > 0 };
        }
        
        public static T GetRandom<T>(this IReadOnlyList<T> list)
        {
            if (list.Count == 0) throw new System.ArgumentException("List is empty");
            return list[Random.Range(0, list.Count)];
        }
    }
}