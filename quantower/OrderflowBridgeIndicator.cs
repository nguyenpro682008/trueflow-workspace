// Quantower indicator skeleton: forwards trades + Level 2 depth from your
// Rithmic (or other) connection to the local orderflow bridge.
//
// Cách dùng:
//   1. Chạy bridge:            node bridge/server.mjs
//   2. Mở index.html, chọn     "Bridge localhost"
//   3. Trong Quantower: tạo indicator C# mới, dán file này, gắn vào chart
//      của symbol bạn có quyền data (vd NQ/ES qua Rithmic).
//
// Lưu ý: tên callback/event của Quantower Algo API thay đổi theo phiên bản.
// Phần HTTP + JSON bên dưới dùng được nguyên trạng; hãy nối 2 điểm được đánh
// dấu TODO vào event trade/depth của phiên bản Quantower bạn đang dùng
// (xem docs: https://api.quantower.com/ — Indicator, Symbol.NewLast,
//  Symbol.NewLevel2 / MarketDepth). Chỉ đẩy data bạn có quyền sử dụng,
//  dùng nội bộ, không phân phối lại data của nhà cung cấp.

using System;
using System.Collections.Concurrent;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace OrderflowBridge
{
    public sealed class BridgeClient : IDisposable
    {
        private static readonly HttpClient Http = new HttpClient();
        private readonly string _url;
        private readonly BlockingCollection<string> _queue = new BlockingCollection<string>(10000);
        private readonly CancellationTokenSource _cts = new CancellationTokenSource();
        private readonly Task _worker;

        public BridgeClient(string url = "http://localhost:8787/ingest")
        {
            _url = url;
            _worker = Task.Run(FlushLoop);
        }

        // side: "buy"  = lệnh mua chủ động khớp tại ask
        //       "sell" = lệnh bán chủ động khớp tại bid
        public void Trade(string symbol, double price, double qty, string side)
        {
            var ts = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            Enqueue($"{{\"type\":\"trade\",\"symbol\":\"{symbol}\",\"price\":{price}," +
                    $"\"qty\":{qty},\"side\":\"{side}\",\"ts\":{ts}}}");
        }

        // bids/asks: các mức [price, size], tốt nhất trước
        public void Depth(string symbol, string bidsJson, string asksJson)
        {
            Enqueue($"{{\"type\":\"depth\",\"symbol\":\"{symbol}\"," +
                    $"\"bids\":{bidsJson},\"asks\":{asksJson}}}");
        }

        private void Enqueue(string json)
        {
            // Không bao giờ chặn thread data của platform: đầy hàng đợi thì bỏ gói cũ.
            if (!_queue.TryAdd(json)) { _queue.TryTake(out _); _queue.TryAdd(json); }
        }

        private async Task FlushLoop()
        {
            var batch = new StringBuilder();
            while (!_cts.IsCancellationRequested)
            {
                try
                {
                    // Gom tối đa ~50ms dữ liệu thành 1 request NDJSON
                    if (_queue.TryTake(out var first, 200, _cts.Token))
                    {
                        batch.Clear().AppendLine(first);
                        var deadline = DateTime.UtcNow.AddMilliseconds(50);
                        while (DateTime.UtcNow < deadline &&
                               _queue.TryTake(out var next, 5))
                            batch.AppendLine(next);

                        using (var content = new StringContent(
                                   batch.ToString(), Encoding.UTF8, "application/x-ndjson"))
                        {
                            await Http.PostAsync(_url, content, _cts.Token);
                        }
                    }
                }
                catch (OperationCanceledException) { break; }
                catch { /* bridge chưa chạy: bỏ qua, indicator vẫn hoạt động */ }
            }
        }

        public void Dispose()
        {
            _cts.Cancel();
            try { _worker.Wait(1000); } catch { }
            _queue.Dispose();
            _cts.Dispose();
        }
    }

    // TODO (nối vào Quantower Algo API của bạn):
    //   private readonly BridgeClient _bridge = new BridgeClient();
    //
    //   // Khi có trade mới (last price + volume + aggressor side):
    //   _bridge.Trade(symbol.Name, price, volume, isBuyAggressor ? "buy" : "sell");
    //
    //   // Khi depth thay đổi (throttle ~100ms):
    //   _bridge.Depth(symbol.Name, bidsJson, asksJson);
    //
    //   // Khi indicator bị gỡ:
    //   _bridge.Dispose();
}
