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
