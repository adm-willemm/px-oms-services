//namespace TypeXtra.Extensions;
//using System;
//using System.Collections.Generic;
//using System.Data.SqlClient;
//using System.Text;

//public static class BaseQueryFactory
//{

//    /// <summary>
//    /// Creates a command for inserting into a table
//    /// </summary>
//    /// <param name="list">A list of the parameters to be inserted for a table</param>
//    /// <param name="database">The database that contains the table</param>
//    /// <param name="table">An enum that contains the table name. The enum value must have a custom short description for the table name</param>
//    /// <param name="errorMessage">The error message to be returned if the query fails</param>
//    /// <returns>The Command Parameter returned can be used for a transaction or ran by itself</returns>
//    //public static CommandParameter<MySqlParameter> GetInsertCommandInputs(List<MySqlParameter> list, Databases database, Enum table, string errorMessage)
//    //{
//    //    if (!Attribute.IsDefined(table.GetType(), typeof(TableEnumAttribute)))
//    //    {
//    //        throw new ArgumentException("table does not have the TableEnumAttribute.");
//    //    }
//    //    var script = string.Empty;
//    //    if (list.IsNotNullOrEmpty())
//    //    {
//    //        string values;
//    //        string parameterNames;
//    //        GetColumnNamesAndValuesForInsert(list, out values, out parameterNames);
//    //        script = string.Format(@"INSERT INTO {0}.{1} ({2}) VALUES ({3});", database.ToString().ToLowerCase(), table.GetMetadata().ShortDescription, values, parameterNames);
//    //    }
//    //    return new CommandParameter<MySqlParameter>(script, list, errorMessage);
//    //}

//    /// <summary>
//    /// Loops the columns for the query to get the parameterized values and parameter names for the insert query.
//    /// </summary>
//    /// <param name="columns">The columns to be </param>
//    /// <param name="values">The string output for the column names to be used in the insert query.</param>
//    /// <param name="parameterNames">The string output for the parameterized values to be used in the insert query.</param>
//    private static void GetColumnNamesAndValuesForInsert(List<SqlParameter> columns, out string values, out string parameterNames)
//    {
//        var valuesBuilder = new StringBuilder(columns.Count * 8);
//        var parameterNamesBuilder = new StringBuilder(columns.Count * 8);

//        if (columns.Count == 0 || columns[0] == null)
//        {
//            throw new Exception("The array of columns was empty or the first column was null.");
//        }

//        string column = columns[0].ParameterName;
//        //substring is used on the parameter name because it contains @ at the beginning
//        valuesBuilder.Append(column.Substring(1));
//        parameterNamesBuilder.Append(column);

//        for (int i = 1; i < columns.Count; i++)
//        {
//            valuesBuilder.Append(",");
//            parameterNamesBuilder.Append(",");
//            column = columns[i].ParameterName;
//            valuesBuilder.Append(column.Substring(1));
//            parameterNamesBuilder.Append(column);
//        }

//        values = valuesBuilder.ToString();
//        parameterNames = parameterNamesBuilder.ToString();
//    }

//    /// <summary>
//    /// Loops the columns for the query to get the parameterized values and parameter names for the insert query.
//    /// </summary>
//    /// <param name="columns">The columns to be </param>
//    /// <param name="values">The string output for the column names to be used in the insert query.</param>
//    /// <param name="parameterNames">The string output for the parameterized values to be used in the insert query.</param>
//    private static void GetColumnNamesAndValuesForInsert(string[] columns, out string values, out string parameterNames)
//    {
//        var valuesBuilder = new StringBuilder(columns.Length * 8);
//        var parameterNamesBuilder = new StringBuilder(columns.Length * 8);

//        if (columns.Length == 0 || columns[0] == null)
//        {
//            throw new Exception("The array of columns was empty or the first column was null.");
//        }

//        string column = columns[0];
//        valuesBuilder.Append(column);
//        parameterNamesBuilder.Append("@").Append(column);

//        for (int i = 1; i < columns.Length; i++)
//        {
//            valuesBuilder.Append(",");
//            parameterNamesBuilder.Append(",");
//            column = columns[i];
//            valuesBuilder.Append(column);
//            parameterNamesBuilder.Append("@").Append(column);
//        }
//        values = valuesBuilder.ToString();
//        parameterNames = parameterNamesBuilder.ToString();
//    }
//}
