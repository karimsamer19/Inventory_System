using System;

namespace api.Authorization;

public static partial class PermissionNames
{
    public static class UnitsOfMeasurement
    {
        public const string View = "UnitsOfMeasurement.View";
        public const string Create = "UnitsOfMeasurement.Create";
        public const string Update = "UnitsOfMeasurement.Update";
        public const string Delete = "UnitsOfMeasurement.Delete";
        public const string ManageProducts = "UnitsOfMeasurement.ManageProducts";
    }
    public static class Products
    {
        public const string View = "Products.View";
        public const string Create = "Products.Create";
        public const string Update = "Products.Update";
        public const string Delete = "Products.Delete";
    }
    public static class Categories
    {
        public const string View = "Categories.View";
        public const string Create = "Categories.Create";
        public const string Update = "Categories.Update";
        public const string Delete = "Categories.Delete";
        public const string ManageProducts = "Categories.ManageProducts";
    }
    public static class Brands
    {
        public const string View = "Brands.View";
        public const string Create = "Brands.Create";
        public const string Update = "Brands.Update";
        public const string Delete = "Brands.Delete";
        public const string ManageProducts = "Brands.ManageProducts";
    }
}
