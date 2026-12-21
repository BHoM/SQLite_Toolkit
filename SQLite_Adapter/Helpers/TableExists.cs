/*
 * This file is part of the Buildings and Habitats object Model (BHoM)
 * Copyright (c) 2015 - 2027, the respective contributors. All rights reserved.
 *
 * Each contributor holds copyright over their respective contributions.
 * The project versioning (Git) records all such contribution source information.
 *                                           
 *                                                                              
 * The BHoM is free software: you can redistribute it and/or modify         
 * it under the terms of the GNU Lesser General Public License as published by  
 * the Free Software Foundation, either version 3.0 of the License, or          
 * (at your option) any later version.                                          
 *                                                                              
 * The BHoM is distributed in the hope that it will be useful,              
 * but WITHOUT ANY WARRANTY; without even the implied warranty of               
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the                 
 * GNU Lesser General Public License for more details.                          
 *                                                                            
 * You should have received a copy of the GNU Lesser General Public License     
 * along with this code. If not, see <https://www.gnu.org/licenses/lgpl-3.0.html>.      
 */

using BH.Engine.Base;
using BH.oM.Base;
using BH.oM.Base.Attributes;
using BH.oM.SQLite.Commands;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace BH.Adapter.SQLite
{
    public partial class SQLiteAdapter
    {
        /***************************************************/
        /**** Public Methods                            ****/
        /***************************************************/

        [Description("Checks if a table exists in the database.")]
        [Input("connection", "Active SQLite database connection.")]
        [Input("tableName", "The table name to check.")]
        [Output("exists", "True if the table exists, false otherwise.")]
        protected bool TableExists(SqliteConnection connection, string tableName)
        {
            try
            {
                // Use Engine method to generate the command
                SQLCommand command = BH.Engine.SQLite.Compute.TableExistsCommand(tableName);
                if (command == null)
                    return false;

                // Execute the command using the existing ExecuteCommand method
                Output<List<object>, bool> result = ExecuteCommand(command);
                if (result.Item2 && result.Item1.Count > 0)
                {
                    Dictionary<string, object> row = result.Item1[0] as Dictionary<string, object>;
                    if (row != null && row.ContainsKey("COUNT(*)"))
                    {
                        long count = System.Convert.ToInt64(row["COUNT(*)"]);
                        return count > 0;
                    }
                }

                return false;
            }
            catch (Exception ex)
            {
                Engine.Base.Compute.RecordWarning($"Error checking if table {tableName} exists: {ex.Message}");
                return false;
            }
        }

        /***************************************************/
    }
}


