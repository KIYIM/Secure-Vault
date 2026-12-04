using System;
using System.Collections.Generic;
using System.Text;

namespace Project_OOD
{
    public abstract class VaultEntry
    {
        private string title;

        public string Title
        {
            get { return title; }
            set
            {
                if (value != "")
                    title = value;
            }
        }

        public VaultEntry(string title)
        {
            Title = title;
        }

        public abstract string GetDisplayText();

        public override string ToString()
        {
            return GetDisplayText();
        }
    }

}
