using AssetManagementSystem.Models;

namespace AssetManagementSystem.Interfaces
{
    public interface IAssetService<T> where T : Asset
    {
        void Add(T asset);

        void DisplayAll();

        T Search(int id);

        bool Delete(int id);

        bool Update(int id, T updatedAsset);
    }
}