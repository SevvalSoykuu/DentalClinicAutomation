using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicalProject.View.Accounting
{
    public class LookupConfig
    {
        public string TableName { get; }
        public string IdColumn { get; }
        public string NameColumn { get; }
        public string StatusColumn { get; }
        public string Title { get; }
        public string FieldLabel { get; }

        public LookupConfig(string tableName, string idColumn, string nameColumn,
                             string statusColumn, string title, string fieldLabel)
        {
            TableName = tableName;
            IdColumn = idColumn;
            NameColumn = nameColumn;
            StatusColumn = statusColumn;
            Title = title;
            FieldLabel = fieldLabel;
        }
    }
}
