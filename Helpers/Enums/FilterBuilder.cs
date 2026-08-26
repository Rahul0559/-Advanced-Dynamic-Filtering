using EmployeeApi.Helpers.Enums;
using EmployeeApi.Models;

using System.Linq.Expressions;
using System.Reflection;

namespace EmployeeApi.Helpers.Filters;

public class FilterBuilder
{
    public IQueryable<Employee> ApplyFilters(
        IQueryable<Employee> query,
        List<FilterRequest> filters)
    {
        if (filters == null || filters.Count == 0)
        {
            return query;
        }

        // Represents: e
        ParameterExpression expressionParameter =
            Expression.Parameter(
                typeof(Employee),
                "e");

        Expression? finalExpression = null;

        foreach (FilterRequest filter in filters)
        {
            // Find Employee property dynamically
            PropertyInfo? propertyInfo =
                typeof(Employee).GetProperty(
                    filter.Field,
                    BindingFlags.IgnoreCase |
                    BindingFlags.Public |
                    BindingFlags.Instance);

            if (propertyInfo == null)
            {
                throw new ArgumentException(
                    $"Field '{filter.Field}' does not exist.");
            }

            // Represents: e.EmployeeId / e.EmployeeName / e.Department
            Expression propertyExpression =
                Expression.Property(
                    expressionParameter,
                    propertyInfo);

            // Find datatype of property
            Type propertyType =
                Nullable.GetUnderlyingType(
                    propertyInfo.PropertyType)
                ?? propertyInfo.PropertyType;

            Expression currentExpression;

            // STRING
            if (propertyType == typeof(string))
            {
                currentExpression =
                    BuildStringExpression(
                        propertyExpression,
                        filter);
            }

            // NUMBER
            else if (IsNumericType(propertyType))
            {
                currentExpression =
                    BuildNumericExpression(
                        propertyExpression,
                        filter,
                        propertyType);
            }

            // BOOLEAN
            else if (propertyType == typeof(bool))
            {
                currentExpression =
                    BuildBooleanExpression(
                        propertyExpression,
                        filter);
            }

            else
            {
                throw new NotSupportedException(
                    $"Datatype '{propertyType.Name}' is not supported.");
            }

            // First filter
            if (finalExpression == null)
            {
                finalExpression = currentExpression;
            }

            // AND
            else if (filter.Condition == FilterCondition.And)
            {
                BinaryExpression binaryExpression =
                    Expression.AndAlso(
                        finalExpression,
                        currentExpression);

                finalExpression = binaryExpression;
            }

            // OR
            else
            {
                BinaryExpression binaryExpression =
                    Expression.OrElse(
                        finalExpression,
                        currentExpression);

                finalExpression = binaryExpression;
            }
        }

        if (finalExpression == null)
        {
            return query;
        }

        // Represents:
        // e => finalExpression
        Expression<Func<Employee, bool>> lambdaExpression =
            Expression.Lambda<Func<Employee, bool>>(
                finalExpression,
                expressionParameter);

        return query.Where(lambdaExpression);
    }


    // =====================================================
    // STRING FILTER
    // =====================================================

    private Expression BuildStringExpression(
        Expression propertyExpression,
        FilterRequest filter)
    {
        if (!Enum.TryParse<StringFilterOperator>(
                filter.Operator,
                true,
                out var operation))
        {
            throw new ArgumentException(
                $"Invalid string operator: {filter.Operator}");
        }

        string? value =
            filter.Values.FirstOrDefault();

        switch (operation)
        {
            case StringFilterOperator.Equal:

                ConstantExpression valueExpression =
                    Expression.Constant(
                        value,
                        typeof(string));

                BinaryExpression binaryExpression =
                    Expression.Equal(
                        propertyExpression,
                        valueExpression);

                return binaryExpression;


            case StringFilterOperator.NotEqual:

                valueExpression =
                    Expression.Constant(
                        value,
                        typeof(string));

                binaryExpression =
                    Expression.NotEqual(
                        propertyExpression,
                        valueExpression);

                return binaryExpression;


            case StringFilterOperator.Contains:

                MethodCallExpression methodCallExpression =
                    Expression.Call(
                        propertyExpression,
                        nameof(string.Contains),
                        null,
                        Expression.Constant(value));

                return methodCallExpression;


            case StringFilterOperator.NotContains:

                methodCallExpression =
                    Expression.Call(
                        propertyExpression,
                        nameof(string.Contains),
                        null,
                        Expression.Constant(value));

                UnaryExpression notExpression =
                    Expression.Not(
                        methodCallExpression);

                return notExpression;


            case StringFilterOperator.StartsWith:

                methodCallExpression =
                    Expression.Call(
                        propertyExpression,
                        nameof(string.StartsWith),
                        null,
                        Expression.Constant(value));

                return methodCallExpression;


            case StringFilterOperator.NotStartsWith:

                methodCallExpression =
                    Expression.Call(
                        propertyExpression,
                        nameof(string.StartsWith),
                        null,
                        Expression.Constant(value));

                notExpression =
                    Expression.Not(
                        methodCallExpression);

                return notExpression;


            case StringFilterOperator.EndsWith:

                methodCallExpression =
                    Expression.Call(
                        propertyExpression,
                        nameof(string.EndsWith),
                        null,
                        Expression.Constant(value));

                return methodCallExpression;


            case StringFilterOperator.NotEndsWith:

                methodCallExpression =
                    Expression.Call(
                        propertyExpression,
                        nameof(string.EndsWith),
                        null,
                        Expression.Constant(value));

                notExpression =
                    Expression.Not(
                        methodCallExpression);

                return notExpression;


            case StringFilterOperator.IsEmpty:

                valueExpression =
                    Expression.Constant(
                        "");

                binaryExpression =
                    Expression.Equal(
                        propertyExpression,
                        valueExpression);

                return binaryExpression;


            case StringFilterOperator.NotEmpty:

                valueExpression =
                    Expression.Constant(
                        "");

                binaryExpression =
                    Expression.NotEqual(
                        propertyExpression,
                        valueExpression);

                return binaryExpression;


            case StringFilterOperator.IsNull:

                valueExpression =
                    Expression.Constant(
                        null,
                        typeof(string));

                binaryExpression =
                    Expression.Equal(
                        propertyExpression,
                        valueExpression);

                return binaryExpression;


            case StringFilterOperator.IsNotNull:

                valueExpression =
                    Expression.Constant(
                        null,
                        typeof(string));

                binaryExpression =
                    Expression.NotEqual(
                        propertyExpression,
                        valueExpression);

                return binaryExpression;


            case StringFilterOperator.In:

                return BuildStringIn(
                    propertyExpression,
                    filter.Values);


            case StringFilterOperator.NotIn:

                Expression stringInExpression =
                    BuildStringIn(
                        propertyExpression,
                        filter.Values);

                return Expression.Not(
                    stringInExpression);


            default:

                throw new NotSupportedException(
                    $"String operator '{operation}' is not supported.");
        }
    }


    // =====================================================
    // STRING IN
    // =====================================================

    private Expression BuildStringIn(
        Expression propertyExpression,
        List<string> values)
    {
        Expression? finalInExpression = null;

        foreach (string value in values)
        {
            ConstantExpression valueExpression =
                Expression.Constant(
                    value);

            BinaryExpression binaryExpression =
                Expression.Equal(
                    propertyExpression,
                    valueExpression);

            if (finalInExpression == null)
            {
                finalInExpression = binaryExpression;
            }
            else
            {
                finalInExpression =
                    Expression.OrElse(
                        finalInExpression,
                        binaryExpression);
            }
        }

        return finalInExpression!;
    }


    // =====================================================
    // NUMERIC FILTER
    // =====================================================

    private Expression BuildNumericExpression(
        Expression propertyExpression,
        FilterRequest filter,
        Type propertyType)
    {
        if (!Enum.TryParse<NumericFilterOperator>(
                filter.Operator,
                true,
                out var operation))
        {
            throw new ArgumentException(
                $"Invalid numeric operator: {filter.Operator}");
        }


        // =================================================
        // BETWEEN
        // =================================================

        if (operation == NumericFilterOperator.Between)
        {
            if (filter.Values.Count != 2)
            {
                throw new ArgumentException(
                    "Between requires two values.");
            }

            object firstValue =
                Convert.ChangeType(
                    filter.Values[0],
                    propertyType);

            object secondValue =
                Convert.ChangeType(
                    filter.Values[1],
                    propertyType);

            ConstantExpression firstValueExpression =
                Expression.Constant(
                    firstValue,
                    propertyType);

            ConstantExpression secondValueExpression =
                Expression.Constant(
                    secondValue,
                    propertyType);

            BinaryExpression greaterThanExpression =
                Expression.GreaterThanOrEqual(
                    propertyExpression,
                    firstValueExpression);

            BinaryExpression lessThanExpression =
                Expression.LessThanOrEqual(
                    propertyExpression,
                    secondValueExpression);

            return Expression.AndAlso(
                greaterThanExpression,
                lessThanExpression);
        }


        // =================================================
        // NOT BETWEEN
        // =================================================

        if (operation == NumericFilterOperator.NotBetween)
        {
            if (filter.Values.Count != 2)
            {
                throw new ArgumentException(
                    "NotBetween requires two values.");
            }

            object firstValue =
                Convert.ChangeType(
                    filter.Values[0],
                    propertyType);

            object secondValue =
                Convert.ChangeType(
                    filter.Values[1],
                    propertyType);

            ConstantExpression firstValueExpression =
                Expression.Constant(
                    firstValue,
                    propertyType);

            ConstantExpression secondValueExpression =
                Expression.Constant(
                    secondValue,
                    propertyType);

            BinaryExpression lessThanExpression =
                Expression.LessThan(
                    propertyExpression,
                    firstValueExpression);

            BinaryExpression greaterThanExpression =
                Expression.GreaterThan(
                    propertyExpression,
                    secondValueExpression);

            return Expression.OrElse(
                lessThanExpression,
                greaterThanExpression);
        }


        // =================================================
        // IN
        // =================================================

        if (operation == NumericFilterOperator.In)
        {
            return BuildNumericIn(
                propertyExpression,
                filter.Values,
                propertyType);
        }


        // =================================================
        // NOT IN
        // =================================================

        if (operation == NumericFilterOperator.NotIn)
        {
            Expression numericInExpression =
                BuildNumericIn(
                    propertyExpression,
                    filter.Values,
                    propertyType);

            return Expression.Not(
                numericInExpression);
        }


        // =================================================
        // NULL
        // =================================================

        if (operation == NumericFilterOperator.IsNull)
        {
            ConstantExpression nullValueExpression =
                Expression.Constant(
                    null,
                    propertyExpression.Type);

            return Expression.Equal(
                propertyExpression,
                nullValueExpression);
        }


        // =================================================
        // NOT NULL
        // =================================================

        if (operation == NumericFilterOperator.IsNotNull)
        {
            ConstantExpression nullValueExpression =
                Expression.Constant(
                    null,
                    propertyExpression.Type);

            return Expression.NotEqual(
                propertyExpression,
                nullValueExpression);
        }


        // =================================================
        // SINGLE VALUE
        // =================================================

        if (filter.Values.Count != 1)
        {
            throw new ArgumentException(
                $"{operation} requires one value.");
        }

        object value =
            Convert.ChangeType(
                filter.Values[0],
                propertyType);

        ConstantExpression valueExpression =
            Expression.Constant(
                value,
                propertyType);


        return operation switch
        {
            NumericFilterOperator.Equal =>
                Expression.Equal(
                    propertyExpression,
                    valueExpression),

            NumericFilterOperator.NotEqual =>
                Expression.NotEqual(
                    propertyExpression,
                    valueExpression),

            NumericFilterOperator.GreaterThan =>
                Expression.GreaterThan(
                    propertyExpression,
                    valueExpression),

            NumericFilterOperator.GreaterThanOrEqual =>
                Expression.GreaterThanOrEqual(
                    propertyExpression,
                    valueExpression),

            NumericFilterOperator.LessThan =>
                Expression.LessThan(
                    propertyExpression,
                    valueExpression),

            NumericFilterOperator.LessThanOrEqual =>
                Expression.LessThanOrEqual(
                    propertyExpression,
                    valueExpression),

            NumericFilterOperator.NotGreaterThan =>
                Expression.LessThanOrEqual(
                    propertyExpression,
                    valueExpression),

            NumericFilterOperator.NotLessThan =>
                Expression.GreaterThanOrEqual(
                    propertyExpression,
                    valueExpression),

            _ =>
                throw new NotSupportedException(
                    $"Operator '{operation}' is not supported.")
        };
    }


    // =====================================================
    // NUMERIC IN
    // =====================================================

    private Expression BuildNumericIn(
        Expression propertyExpression,
        List<string> values,
        Type propertyType)
    {
        Expression? finalInExpression = null;

        foreach (string value in values)
        {
            object convertedValue =
                Convert.ChangeType(
                    value,
                    propertyType);

            ConstantExpression valueExpression =
                Expression.Constant(
                    convertedValue,
                    propertyType);

            BinaryExpression binaryExpression =
                Expression.Equal(
                    propertyExpression,
                    valueExpression);

            if (finalInExpression == null)
            {
                finalInExpression = binaryExpression;
            }
            else
            {
                finalInExpression =
                    Expression.OrElse(
                        finalInExpression,
                        binaryExpression);
            }
        }

        return finalInExpression!;
    }


    // =====================================================
    // BOOLEAN FILTER
    // =====================================================

    private Expression BuildBooleanExpression(
        Expression propertyExpression,
        FilterRequest filter)
    {
        if (!Enum.TryParse<BooleanFilterOperator>(
                filter.Operator,
                true,
                out var operation))
        {
            throw new ArgumentException(
                $"Invalid boolean operator: {filter.Operator}");
        }

        if (filter.Values.Count != 1)
        {
            throw new ArgumentException(
                $"{operation} requires one value.");
        }

        if (!bool.TryParse(
                filter.Values[0],
                out bool value))
        {
            throw new ArgumentException(
                $"'{filter.Values[0]}' is not a valid boolean.");
        }

        ConstantExpression valueExpression =
            Expression.Constant(
                value,
                typeof(bool));

        return operation switch
        {
            BooleanFilterOperator.Equal =>
                Expression.Equal(
                    propertyExpression,
                    valueExpression),

            BooleanFilterOperator.NotEqual =>
                Expression.NotEqual(
                    propertyExpression,
                    valueExpression),

            _ =>
                throw new NotSupportedException(
                    $"Operator '{operation}' is not supported.")
        };
    }


    // =====================================================
    // NUMERIC TYPE CHECK
    // =====================================================

    private bool IsNumericType(Type type)
    {
        return type == typeof(byte)
            || type == typeof(short)
            || type == typeof(int)
            || type == typeof(long)
            || type == typeof(float)
            || type == typeof(double)
            || type == typeof(decimal);
    }
}