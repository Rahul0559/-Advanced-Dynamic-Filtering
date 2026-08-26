namespace EmployeeApi.Helpers.Enums;
public enum JsonFilterOperator
{
    Equal,
    NotEqual,

    Contains,
    NotContains,

    HasProperty,
    NotHasProperty,

    IsNull,
    IsNotNull
}