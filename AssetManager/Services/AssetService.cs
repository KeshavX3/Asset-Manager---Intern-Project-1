using AssetManagementSystem.Interfaces;
using AssetManagementSystem.Models;

namespace AssetManagementSystem.Services
{
    public class AssetService<T> : IAssetService<T> where T : Asset
    {
        private List<T> assets = new List<T>();

        public void Add(T asset)
        {
            assets.Add(asset);
            Console.WriteLine("\nAsset Added Successfully.");
        }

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
                Console.WriteLine("-------------------------------");
            }
        }

        public T Search(int id)
        {
            foreach (T asset in assets)
            {
                if (asset.Id == id)
                    return asset;
            }

            return null;
        }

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