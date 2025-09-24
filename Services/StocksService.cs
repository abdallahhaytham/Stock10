using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Services.Helpers;
using StockAppwithxUnit.Data;
using StockAppwithxUnit.Entities;
using StockAppwithxUnit.ServiceContract;
using StocksApp.ServiceContract.DTO;

namespace StockAppwithxUnit.Services
{
    public class StocksService : IStocksService
    {
        private readonly AppDbContext _context;

        public StocksService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<BuyOrderResponse> CreateBuyOrder(BuyOrderRequest buyOrderRequest)
        {
            if (buyOrderRequest == null)
            {
                throw new ArgumentNullException(nameof(buyOrderRequest));
            }
            ValidationHelper.ModelValidation(buyOrderRequest);

            BuyOrder buyOrder= buyOrderRequest.BuyOrder();

            buyOrder.BuyOrderId=Guid.NewGuid();

        await    _context.AddAsync(buyOrder);

            await _context.SaveChangesAsync();

           
            return  buyOrder.ToBuyOrderResponse();
            
        }

        public async Task<SellOrderResponse> CreateSellOrder(SellOrderRequest? sellOrderRequest)
        {
            if (sellOrderRequest == null)
            {
                throw new ArgumentNullException(nameof(sellOrderRequest));
            }
            ValidationHelper.ModelValidation(sellOrderRequest);

            SellOrder sellOrder = sellOrderRequest.ToSellOrder();

            sellOrder.SellOrderID = Guid.NewGuid();

            
            await _context.AddAsync(sellOrder);
            await _context.SaveChangesAsync();

         
            return sellOrder.ToSellOrderResponse();

        }

        public async Task<List<BuyOrderResponse>> GetBuyOrders()

        {
            
            return await  _context.buyOrders.Select( temp => temp.ToBuyOrderResponse()).ToListAsync();
        }

        public async Task<List<SellOrderResponse>> GetSellOrders()
        {


            return await _context.sellOrders.Select(temp => temp.ToSellOrderResponse()).ToListAsync();


        }
    }
}
