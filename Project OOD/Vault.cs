using System;
using System.Collections.Generic;
using System.Text;

namespace Project_OOD
{
    public class Vault
    {
        private List<VaultEntry> entries = new List<VaultEntry>();

        public void AddEntry(VaultEntry entry)
        {
            entries.Add(entry);
        }

        public void RemoveEntry(VaultEntry entry)
        {
            entries.Remove(entry);
        }

        public List<VaultEntry> GetEntries()
        {
            return new List<VaultEntry>(entries);
        }

        public List<VaultEntry> Search(string query)
        {
            List<VaultEntry> results = new List<VaultEntry>();

            foreach (VaultEntry entry in entries)
            {
                if (entry.Title.ToLower().Contains(query.ToLower()))
                    results.Add(entry);
            }

            return results;
        }
    }
}
