namespace EmployeeApi.Helpers.Enums;
public enum StringFilterOperator
{
    Equal,
    NotEqual,

    Contains,
    NotContains,

    StartsWith,
    NotStartsWith,

    EndsWith,
    NotEndsWith,

    In,
    NotIn,

    IsEmpty,
    NotEmpty,

    IsNull,
    IsNotNull
}