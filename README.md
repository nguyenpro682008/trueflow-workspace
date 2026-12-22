# Orderflow app — MVP theo hướng trong video

Bản dựng lại theo đúng kiến trúc video mô tả, ở mức MVP chạy được ngay.
Chỉ dùng nội bộ; không phải lời khuyên đầu tư.

## Chạy ngay

Mở `index.html` trong trình duyệt. Mặc định là **Demo** (data mô phỏng) để
thấy footprint/delta/volume profile/DOM ngay lập tức.

- **Live Binance**: data thật, công khai, từ Binance public WebSocket
  (aggTrade + depth20) — BTC/ETH/SOL/BNB. Đây là cách kiểm chứng logic
  orderflow mà không cần tài khoản data futures.
- **Bridge localhost**: nhận data từ indicator của bạn (xem dưới).

## Kiến trúc (đối chiếu 6 bước trong video)

| Bước trong video | Ở đây |
|---|---|
| 1. Data Rithmic Level 2 | Indicator trên platform bạn có quyền data đẩy về bridge |
| 2. Viết indicator cho ATAS / MotiveWave / Quantower / Sierra | `quantower/OrderflowBridgeIndicator.cs` (skeleton, nối event theo docs của platform) |
| 3. Dựng sườn bằng REA | REA 7.2.0 đã cài (`~/.local/bin/rea`); dùng để tham khảo cấu trúc giao diện của app mẫu khi cần mở rộng |
| 4. Logic (delta, imbalance…) | Trong `index.html`: delta = ask − bid, CVD, imbalance ≥ 3:1, POC/VAH/VAL |
| 5. Data option | Chưa nối — cần API key của bạn (Unusual Whales / Quanted Options…) |
| 6. Ráp lại | `bridge/server.mjs` (localhost) + `index.html` |

## Nối data futures thật (Rithmic qua Quantower)

```bash
node bridge/server.mjs        # http://localhost:8787
```

1. Mở `index.html`, bấm **Bridge localhost**.
2. Trong Quantower (bản free qua AMP như video nói), tạo indicator C# từ
   `quantower/OrderflowBridgeIndicator.cs`, gắn vào chart NQ/ES… mà tài
   khoản Rithmic của bạn có quyền data.
3. Indicator POST trade/depth về `http://localhost:8787/ingest`;
   bridge chuyển tiếp cho giao diện qua SSE.

Định dạng gói tin xem trong `bridge/server.mjs`.

## Đã có trong MVP

- Footprint bid × ask theo từng mức giá, viền vàng cho imbalance ≥ 3:1
- Delta từng nến + CVD phiên, large trades
- Volume profile với POC / VAH / VAL (value area 70%)
- DOM ladder Level 2 (heatmap thanh ngang)
- Panel "Orderflow plan" tự tóm tắt bias + vùng giá trị
- Chọn symbol, khung footprint 1m / 5m / 15m

## Bước tiếp theo gợi ý

1. Nối Quantower + Rithmic thật. Tick size futures đã có sẵn preset:
   NQ/MNQ/ES/MES = 0.25, CL = 0.01, GC = 0.10 (chọn symbol trong nhóm
   "Futures" rồi bấm Bridge localhost; Live Binance chỉ dành cho crypto).
2. Thêm heatmap lịch sử (Bookmap-style) từ depth snapshots.
3. Nối options data (gamma levels, flow) nếu bạn có API key.
4. Lưu trữ lịch sử (SQLite) để replay/backtest.
5. Dùng REA phân tích một app mẫu cụ thể nếu muốn sao chép một tính năng
   giao diện nhất định — gửi mình file/link của app đó.

Lưu ý: chỉ dùng data bạn có quyền truy cập, tuân thủ điều khoản của nhà
cung cấp data/platform; không phân phối lại data và không dùng để kinh
doanh nếu giấy phép không cho phép.
## Workspace v2 (theo lõi rút ra từ video thứ hai)

Xem `CORE.md` — bản đồ module + lộ trình. App hiện có 4 tab:
**Tổng quan** (thẻ NQ/ES/QQQ/SPY/VIX, thiên hướng phiên, mức then chốt),
**Orderflow** (footprint/DOM/profile), **Option Terminal** (trade plan gamma,
strike profile GEX, term structure, net drift — demo, chờ API options),
**Nhật ký** (ghi lệnh, win rate, PnL; lưu local).
