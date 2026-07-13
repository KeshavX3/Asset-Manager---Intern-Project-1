using System;

namespace AssetManagementSystem.Models
{
    public abstract class Asset
    {
        // Common properties for all assets
        public int Id { get; set; }
        public string Name { get; set; }

        // Constructor
        protected Asset(int id, string name)
        {
            Id = id;
            Name = name;
        }

        // Every derived class must implement its own display method
        public abstract void Display();
    }
}