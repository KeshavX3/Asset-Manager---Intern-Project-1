using System;
using System.Collections.Generic;
using AssetManagementSystem.Interfaces;
using AssetManagementSystem.Models;

namespace AssetManagementSystem.Services
{
    public class AssetService<T> : IAssetService<T> where T : Asset
    {
        private List<T> assets;

        public AssetService()
        {
            assets = new List<T>();
        }

        // Add Asset
        public void Add(T asset)
        {
            assets.Add(asset);
            Console.WriteLine("\nAsset Added Successfully.");
        }

        // Display All Assets
        public void DisplayAll()
        {
            if (assets.Count == 0)
            {
                Console.WriteLine("\nNo Assets Found.");
                return;
            }

            foreach (T asset in assets)
            {
                asset.Display();
                Console.WriteLine("--------------------------------");
            }
        }

        // Search Asset
        public T Search(int id)
        {
            foreach (T asset in assets)
            {
                if (asset.Id == id)
                {
                    return asset;
                }
            }

            return null;
        }

        // Delete Asset
        public bool Delete(int id)
        {
            T asset = Search(id);

            if (asset != null)
            {
                assets.Remove(asset);
                return true;
            }

            return false;
        }

        // Update Asset
        public bool Update(int id, T updatedAsset)
        {
            for (int i = 0; i < assets.Count; i++)
            {
                if (assets[i].Id == id)
                {
                    assets[i] = updatedAsset;
                    return true;
                }
            }

            return false;
        }
    }
}