namespace ManagementSystem.DataServices.Service
{
    public class MstPriceListService
    {
        public MstPriceListService() { }

        public List<ModelValidation> CanContinueAction(ServiceAction action, MstPriceList model)
        {
            var validations = new List<ModelValidation>();

            if (action == ServiceAction.Delete)
            {
                if (model.PLId <= 0)
                    validations.Add(ModelValidation.FieldIsRequired(nameof(MstPriceList), nameof(model.PLId), model.PLId.ToString()));
            }
            else
            {
                if (string.IsNullOrWhiteSpace(model.SupplierCode))
                    validations.Add(ModelValidation.FieldIsRequired(nameof(MstPriceList), nameof(model.SupplierCode), model.SupplierCode));

                if (string.IsNullOrWhiteSpace(model.PLCode))
                    validations.Add(ModelValidation.FieldIsRequired(nameof(MstPriceList), nameof(model.PLCode), model.PLCode));

                if (string.IsNullOrWhiteSpace(model.PLName))
                    validations.Add(ModelValidation.FieldIsRequired(nameof(MstPriceList), nameof(model.PLName), model.PLName));

                if (IsExists(action, model))
                    validations.Add(ModelValidation.PKAlreadyExists(nameof(MstPriceList), nameof(model.PLCode), model.PLCode));
            }

            return validations;
        }

        public List<MstPriceList> GetMstPriceLists()
        {
            using var context = new ManagementSystemContext();
            return context.MstPriceLists
                .OrderBy(p => p.SupplierCode)
                .ThenBy(p => p.PLCode)
                .ToList();
        }

        public MstPriceList? GetMstPriceListById(int plId)
        {
            if (plId == 0) throw new ArgumentNullException(nameof(plId));

            using var context = new ManagementSystemContext();
            return context.MstPriceLists.SingleOrDefault(u => u.PLId == plId);
        }

        public bool IsExists(ServiceAction action, MstPriceList model)
        {
            if (action != ServiceAction.Add) return false;

            using var context = new ManagementSystemContext();
            return context.MstPriceLists.Any(u => u.PLId != model.PLId && u.PLCode == model.PLCode);
        }

        public int CreateMstPriceList(MstPriceList item)
        {
            using var context = new ManagementSystemContext();
            var now = DateTime.Now;
            item.CreatedAt = now;
            item.ModifiedAt = now;

            context.MstPriceLists.Add(item);
            return context.SaveChanges();
        }

        public int UpdateMstPriceList(MstPriceList item)
        {
            using var context = new ManagementSystemContext();
            var existing = context.MstPriceLists.SingleOrDefault(u => u.PLId == item.PLId);
            if (existing == null) return 0;

            existing.SupplierCode = item.SupplierCode;
            existing.PLDate = item.PLDate;
            existing.PLCode = item.PLCode;
            existing.PLName = item.PLName;
            existing.PLDescription = item.PLDescription;
            existing.Colour = item.Colour;
            existing.RateRMB = item.RateRMB;
            existing.RateUSD = item.RateUSD;
            existing.ModalIDR = item.ModalIDR;
            existing.UPPriceIDR = item.UPPriceIDR;
            existing.ShippingCostIDR = item.ShippingCostIDR;
            existing.SellPriceIDR = item.SellPriceIDR;
            existing.DiscountPercentage = item.DiscountPercentage;
            existing.DiscountIDR = item.DiscountIDR;
            existing.ModifiedAt = DateTime.Now;
            existing.ModifiedBy = item.ModifiedBy;

            context.MstPriceLists.Update(existing);
            return context.SaveChanges();
        }

        public bool DeleteMstPriceList(int plId)
        {
            if (plId == 0) throw new ArgumentNullException(nameof(plId));

            using var context = new ManagementSystemContext();
            var existing = context.MstPriceLists.SingleOrDefault(u => u.PLId == plId);
            if (existing == null) return false;

            context.MstPriceLists.Remove(existing);
            return context.SaveChanges() > 0;
        }
    }
}