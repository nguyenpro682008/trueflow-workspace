# UI-REFERENCE.md — Cấu trúc giao diện rút ra bằng REA (2026-12-22)

Chủ dự án cung cấp 2 file tham khảo; phân tích tĩnh bằng REA 7.2.0
(`analyze-javascript-application`, structure-only), không chạy app.
Chỉ ghi lại cấu trúc/ý tưởng bố cục để tự dựng giao diện riêng.

## OpenMarket (Linux .deb, bản 0.1.11)
- Electron desktop shell cho chart web: `app.asar` chỉ 2.2 MB, 269 file JS,
  phần first-party nằm ở `dist/main/*` + `dist/preload/*`.
- Module main đáng chú ý: `titlebar`, `view-area`, `navigation`, `menu`,
  `context-menu`, `window-state`, `browser-signin`, `downloads`, `updater`.
- Bài học bố cục: cửa sổ tối giản — thanh tiêu đề tùy biến + một vùng view
  chart chiếm gần hết màn hình; tính năng phụ nằm trong menu/context menu.
- Bản Linux là đủ để phân tích; bản macOS cùng lõi Electron/UI web nên
  không cần thêm, trừ khi muốn đối chiếu khác biệt nền tảng.

## TradingView (Windows .msix, bản 3.5.1)
- Electron app lớn: `app.asar` 38 MB, REA examined 7.010 mục.
- Bài học bố cục (từ app + trang chart công khai): thanh trên cùng
  (symbol/timeframe/indicators/layout), toolbar vẽ dọc bên trái,
  chart trung tâm với trục giá phải + trục thời gian dưới,
  panel phải (watchlist/DOM), hộp thoại Indicators/Settings.

## Kết hợp với video TrueVision → sườn UI v3 của TrueFlow
1. Titlebar kiểu OpenMarket: gọn, symbol + trạng thái data + giá.
2. Thanh phiên Asia/London/New York/Daily + tab module (video).
3. Toolbar vẽ bên trái kiểu TradingView.
4. Chart orderflow trung tâm, DOM/volume profile/plan bên phải.
5. Modal Indicators với công tắc bật/tắt từng lớp.
6. Thanh Replay dưới chart (play/tốc độ/trượt thời gian).

## Chart mã nguồn mở trên GitHub (tham khảo 2026-12-22)
- 11charts/11charts-app: footprint, delta clusters, CVD, volume profile,
  TPO, DOM ladder, big trades; ghi tape ra đĩa để replay phiên đã xem.
- Azhagesan-dev/OrderFlowMap (MIT): heatmap kiểu Bookmap trong trình duyệt,
  trade bubbles, DOM, volume profile, CVD, phát hiện liquidity wall.
- ianfigueroa/TapeFlow: tape + whale highlighting, footprint heatmap,
  DOM imbalance, CVD overlay, POC, cảnh báo spoofing/wall, paper trading.
- dylanpersonguy/OpenCharts: terminal trong trình duyệt trên Lightweight
  Charts — drawing tools, indicators, session replay, watchlist, DOM,
  order ticket, paper trading.
- tradingview/lightweight-charts: thư viện chart HTML5 nhỏ/nhanh
  (cân nhắc dùng khi cần chart nến mượt; hiện tại tự vẽ canvas).

Áp dụng vào UI v4: nền heatmap thanh khoản + nhãn liquidity wall,
bong bóng lệnh lớn, dải CVD, tape strip, 3 chế độ chart
(Heatmap/Footprint/Nến, phím 1/2/3), phím I mở Indicators.
