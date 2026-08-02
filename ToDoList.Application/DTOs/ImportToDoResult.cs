using System;
using System.Collections.Generic;
using System.Text;

namespace ToDoList.Application.DTOs
{
    public class ImportToDoResult
    {
        public int TotalRows { get; set; }

        public int Imported { get; set; }

        public int Failed { get; set; }

        public List<ImportError> Errors { get; set; } = [];
    }
}
