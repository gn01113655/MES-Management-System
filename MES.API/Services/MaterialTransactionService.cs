using MES.API.DTOs;
using MES.API.Exceptions;
using MES.API.Models;
using MES.API.Repositories.Interfaces;
using MES.API.Services.Interfaces;

namespace MES.API.Services
{
    public class MaterialTransactionService : IMaterialTransactionService
    {
        private readonly IMaterialTransactionRepository _repository;

        public MaterialTransactionService(IMaterialTransactionRepository repository) =>
            _repository = repository;

        public Task<List<MaterialTransaction>> GetAllAsync() =>
            _repository.GetAllAsync();

        public Task<List<MaterialTransaction>> GetByMaterialCodeAsync(string materialCode)
        {
            if (string.IsNullOrWhiteSpace(materialCode))
                throw new BusinessException("物料編號不可空白。", 400);

            return _repository.GetByMaterialCodeAsync(materialCode.Trim());
        }

        public Task<MaterialTransaction> CreateAsync(
            CreateMaterialTransactionRequest request)
        {
            if (request == null)
                throw new BusinessException("異動資料不可為空。", 400);

            var materialCode = request.MaterialCode?.Trim();
            var type = request.TransactionType?.Trim().ToUpperInvariant();

            if (string.IsNullOrWhiteSpace(materialCode))
                throw new BusinessException("物料編號不可空白。", 400);

            if (type is not ("IN" or "OUT" or "ADJUST"))
                throw new BusinessException("異動類型必須是 IN、OUT 或 ADJUST。", 400);

            if (request.Quantity == 0)
                throw new BusinessException("異動數量不可為 0。", 400);

            if ((type == "IN" || type == "OUT") && request.Quantity < 0)
                throw new BusinessException("入庫及出庫數量必須為正數。", 400);

            if (request.Quantity > 999999999999999.999m ||
                request.Quantity < -999999999999999.999m)
                throw new BusinessException("異動數量超出資料庫允許範圍。", 400);

            var transaction = new MaterialTransaction
            {
                MaterialCode = materialCode,
                TransactionType = type!,
                Quantity = request.Quantity,
                Remark = request.Remark?.Trim()
            };

            return _repository.CreateAndUpdateStockAsync(transaction);
        }
    }
}
