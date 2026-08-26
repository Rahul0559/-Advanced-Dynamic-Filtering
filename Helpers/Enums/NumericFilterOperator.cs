namespace EmployeeApi.Helpers.Enums;
public enum NumericFilterOperator
{
    Equal,
    NotEqual,

    GreaterThan,
    GreaterThanOrEqual,

    LessThan,
    LessThanOrEqual,

    NotGreaterThan,
    NotLessThan,

    Between,
    NotBetween,

    In,
    NotIn,

    IsNull,
    IsNotNull
}