using System;

namespace App.Models.DI
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, Inherited = true, AllowMultiple = false)]
    public class ProvideAttribute : Attribute
    {
        
    }
}