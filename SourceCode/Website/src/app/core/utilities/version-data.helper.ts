import { VersionInfo } from 'app/core/domains/system-management/version/version.model';

// ─── Shared HTML blocks ───────────────────────────────────────────────────────

const COMMON_V1_VI = `
<h3>&#x1F389; Phiên bản chính thức đầu tiên</h3>
<p>Phiên bản <strong>1.0.0</strong> đánh dấu lần ra mắt chính thức của hệ thống <strong>Servibot Management</strong> — nền tảng quản lý vận chuyển quốc tế toàn diện.</p>
<hr/>
<h4>&#x1F4E6; Vận đơn</h4>
<ul>
  <li>Tạo vận đơn đơn lẻ hoặc hàng loạt, cập nhật và xóa vận đơn ở trạng thái Draft.</li>
  <li>In nhãn hàng loạt và tải về dạng PDF (<em>Generate / Get Labels</em>).</li>
  <li>Hủy nhãn, tra cứu hành trình thời gian thực (<em>Track</em>).</li>
  <li>Tính cước phí tức thì không tạo vận đơn (<em>Get Rate</em>).</li>
  <li>Hỗ trợ đa đơn vị: <code>LBS_IN</code>, <code>OZ_IN</code>, <code>KG_CM</code>; loại hàng: <code>doc</code>, <code>pak</code>, <code>wpx</code>; điều khoản thuế: <code>DDP</code>, <code>DDU</code>.</li>
</ul>
<h4>&#x1F4CD; Địa chỉ kho gửi hàng</h4>
<ul>
  <li>Quản lý danh sách địa chỉ gửi hàng theo nhóm tài khoản.</li>
  <li>Quy trình phê duyệt: Pending → Approved / Rejected.</li>
  <li>Hỗ trợ 15+ loại mã thuế quốc tế (VAT, EIN, IOSS, EORI…).</li>
</ul>
<h4>&#x1F4B3; Ví &amp; Thanh toán</h4>
<ul>
  <li>Ví điện tử đa tiền tệ, kiểm tra số dư, giới hạn tín dụng, cảnh báo số dư thấp.</li>
  <li>Lịch sử giao dịch, nạp tiền (Top-up), đối soát vận đơn (Shipment Adjustment).</li>
</ul>`;

const COMMON_V1_EN = `
<h3>&#x1F389; First Official Release</h3>
<p>Version <strong>1.0.0</strong> marks the official launch of <strong>Servibot Management</strong> — a comprehensive international shipping management platform.</p>
<hr/>
<h4>&#x1F4E6; Shipments</h4>
<ul>
  <li>Create single or bulk shipments, update and delete shipments in Draft status.</li>
  <li>Bulk label printing and download as PDF (<em>Generate / Get Labels</em>).</li>
  <li>Cancel labels, real-time shipment tracking (<em>Track</em>).</li>
  <li>Instant rate calculation without creating a shipment (<em>Get Rate</em>).</li>
  <li>Multi-unit support: <code>LBS_IN</code>, <code>OZ_IN</code>, <code>KG_CM</code>; package types: <code>doc</code>, <code>pak</code>, <code>wpx</code>; duty terms: <code>DDP</code>, <code>DDU</code>.</li>
</ul>
<h4>&#x1F4CD; Store Addresses</h4>
<ul>
  <li>Manage sender addresses per account group.</li>
  <li>Approval workflow: Pending → Approved / Rejected.</li>
  <li>Support for 15+ international tax ID types (VAT, EIN, IOSS, EORI…).</li>
</ul>
<h4>&#x1F4B3; Wallet &amp; Billing</h4>
<ul>
  <li>Multi-currency digital wallet with balance check, credit limit and low-balance alerts.</li>
  <li>Transaction history, top-up orders and shipment adjustments.</li>
</ul>`;

// ─── Admin-specific blocks ────────────────────────────────────────────────────

const ADMIN_EXTRA_VI = `
<h4>&#x1F465; Quản lý tài khoản</h4>
<ul>
  <li>Xác thực Keycloak OAuth2 / JWT, phân quyền theo nhóm tài khoản.</li>
  <li>Quản lý tài khoản admin, support và khách hàng.</li>
</ul>
<h4>&#x1F6A7; Nhà cung cấp</h4>
<ul>
  <li>Quản lý Vendor, hợp đồng, dịch vụ, SLA, Geo Routing, Geo Embargo, Special Handling Rule.</li>
</ul>
<h4>&#x1F4CA; Báo cáo &amp; Đối soát</h4>
<ul>
  <li>Báo cáo vận đơn toàn hệ thống, xuất Excel / PDF.</li>
  <li>Đối soát chi phí vận chuyển với nhà cung cấp.</li>
</ul>
<h4>&#x2699;&#xFE0F; Hệ thống</h4>
<ul>
  <li>Cấu hình hệ thống, múi giờ, tỷ giá ngoại tệ, thông tin quốc gia.</li>
  <li>Quản lý phiên bản phần mềm và ghi chú phát hành.</li>
</ul>`;

const ADMIN_EXTRA_EN = `
<h4>&#x1F465; Account Management</h4>
<ul>
  <li>Keycloak OAuth2 / JWT authentication with account-group-based authorization.</li>
  <li>Manage admin, support, and customer accounts.</li>
</ul>
<h4>&#x1F6A7; Vendor Management</h4>
<ul>
  <li>Manage vendors, contracts, services, SLA, Geo Routing, Geo Embargo, and Special Handling Rules.</li>
</ul>
<h4>&#x1F4CA; Reports &amp; Reconciliation</h4>
<ul>
  <li>System-wide shipment reports, export to Excel / PDF.</li>
  <li>Cost reconciliation with carriers.</li>
</ul>
<h4>&#x2699;&#xFE0F; System</h4>
<ul>
  <li>System settings, timezones, currency exchange rates, country info.</li>
  <li>Software version management and release notes.</li>
</ul>`;

// ─── Customer-specific blocks ─────────────────────────────────────────────────

const CUSTOMER_EXTRA_VI = `
<h4>&#x1F4CA; Báo cáo</h4>
<ul>
  <li>Báo cáo vận đơn cá nhân theo kỳ, xuất Excel / PDF.</li>
</ul>
<h4>&#x1F514; Thông báo</h4>
<ul>
  <li>Nhận thông báo realtime khi số dư thấp, đối soát hoàn tiền hoặc khấu trừ.</li>
</ul>
<hr/>
<p><em>Xem tài liệu hướng dẫn tại mục <strong>Tài liệu</strong> hoặc truy cập <a href="https://developer.servibot.com" target="_blank">developer.servibot.com</a>.</em></p>`;

const CUSTOMER_EXTRA_EN = `
<h4>&#x1F4CA; Reports</h4>
<ul>
  <li>Personal shipment reports by period, export to Excel / PDF.</li>
</ul>
<h4>&#x1F514; Notifications</h4>
<ul>
  <li>Realtime alerts for low balance, refund or deduction adjustments.</li>
</ul>
<hr/>
<p><em>See the user guide under <strong>Documents</strong> or visit <a href="https://developer.servibot.com" target="_blank">developer.servibot.com</a>.</em></p>`;

// ─── Exported version lists ───────────────────────────────────────────────────

export const ADMIN_VERSIONS_VI: Partial<VersionInfo>[] = [
    {
        VersionInfoId: 1,
        Major: 1, Minor: 0, Patch: 0,
        ReleaseDate: '2026-04-01T00:00:00',
        ReleaseNote: COMMON_V1_VI + ADMIN_EXTRA_VI,
    },
];

export const ADMIN_VERSIONS_EN: Partial<VersionInfo>[] = [
    {
        VersionInfoId: 1,
        Major: 1, Minor: 0, Patch: 0,
        ReleaseDate: '2026-04-01T00:00:00',
        ReleaseNote: COMMON_V1_EN + ADMIN_EXTRA_EN,
    },
];

export const CUSTOMER_VERSIONS_VI: Partial<VersionInfo>[] = [
    {
        VersionInfoId: 1,
        Major: 1, Minor: 0, Patch: 0,
        ReleaseDate: '2026-04-01T00:00:00',
        ReleaseNote: COMMON_V1_VI + CUSTOMER_EXTRA_VI,
    },
];

export const CUSTOMER_VERSIONS_EN: Partial<VersionInfo>[] = [
    {
        VersionInfoId: 1,
        Major: 1, Minor: 0, Patch: 0,
        ReleaseDate: '2026-04-01T00:00:00',
        ReleaseNote: COMMON_V1_EN + CUSTOMER_EXTRA_EN,
    },
];
