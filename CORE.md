# Lõi hệ thống rút ra từ video (bản đồ để làm theo)

Video cho thấy sản phẩm hoàn chỉnh không phải một chart đơn lẻ, mà là một
**workspace nhiều module dùng chung một lớp data**. Đây là lõi mình sẽ bám theo
khi xây tiếp — chức năng tương đương, giao diện/nội dung tự dựng, không sao
chép nguyên văn của họ.

## 1. Lớp data (nền của mọi thứ)
- Futures Level 2 + trades: Rithmic qua platform (Quantower/ATAS/MotiveWave/
  Sierra) → indicator → localhost bridge. *(Đã có khung: `bridge/` + `quantower/`)*
- Options: QQQ/SPY/SPX/VIX — flow, GEX/DEX/VEX, gamma levels, IV surface,
  term structure, dark pool. Cần API key của người dùng.
- Bổ trợ: lịch kinh tế, sentiment, heatmap cổ phiếu, giá tham chiếu
  (TradingView/Databento/crypto perp cho QQQ/SPY ngoài giờ).

## 2. Workspace (nhiều tab, nhiều panel kéo-thả)
Quan sát trong video: tab theo phiên (Asia/London/Daily), panel widget hóa —
thêm/bớt widget, lưu layout. Module chính:

| Module | Nội dung cốt lõi | Trạng thái ở app mình |
|---|---|---|
| Tổng quan | Thẻ NQ/ES/QQQ/SPY, thiên hướng phiên, mức then chốt | ✅ v2 (demo) |
| Orderflow | Footprint, volume profile, DOM ladder, delta/CVD, big trades, imbalance, heatmap | ✅ v1, cần heatmap lịch sử |
| Option Terminal | Trade Plan (call/put wall, gamma flip, max pain), strike profile GEX, term structure, surface, net drift, sentiment | ✅ v2 khung (demo), chờ API |
| Replay | Phát lại phiên theo phút, tua tốc độ | ⏳ cần lưu trữ lịch sử |
| Backtest / Option calculator | Chiến lược option, payoff, backtest phiên cũ | ⏳ |
| Nhật ký | Ghi lệnh, thống kê kỷ luật/PnL | ✅ v2 (local) |
| Indicators/Scripts | Thư viện 100+ indicator, script tùy chỉnh | ⏳ mở rộng dần |
| Tích hợp | Extension TradingView, indicator ATAS, API cho AI/agent | ⏳ |

## 3. Nguyên tắc thiết kế rút ra
1. **Một nguồn data, nhiều góc nhìn**: cùng dòng trade/depth nuôi footprint,
   DOM, profile, plan — không module nào tự lấy data riêng.
2. **Plan trước phiên**: mọi module đều quy về "mức giá then chốt + kịch bản"
   (bias, vùng hấp thụ, điểm vô hiệu) thay vì tín hiệu mua/bán rời rạc.
3. **Gamma quy đổi về futures**: mức option QQQ/SPY được chiếu sang NQ/ES để
   trade futures theo tường gamma.
4. **Replay là vòng lặp học**: ghi lại toàn bộ phiên để phát lại và backtest —
   cần lớp lưu trữ (SQLite) ngay từ sớm.
5. **API mở**: data option/orderflow xuất qua API để AI/agent và indicator
   bên ngoài (ATAS/TradingView) dùng chung.

## 4. Lộ trình làm theo
1. ✅ MVP orderflow + bridge localhost + preset futures.
2. ✅ Workspace v2: Tổng quan / Orderflow / Option Terminal / Nhật ký (demo data).
3. Nối data thật: Quantower+Rithmic (futures) và API options của người dùng.
4. Lưu trữ phiên (SQLite) → Replay + heatmap lịch sử kiểu Bookmap.
5. Gamma mapping QQQ→NQ, SPY→ES; trade plan tự động theo mức gamma.
6. Backtest/option calculator, thư viện indicator, extension TradingView.
