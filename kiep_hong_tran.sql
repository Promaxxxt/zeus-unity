-- ============================================================
-- KIẾP HỒNG TRẦN — KÉN RỂ VUA HÙNG & CƯỚI MỊ NƯƠNG
-- Database Schema & Item Templates (ID 2108..2114, icon < 32767)
-- ============================================================

CREATE TABLE IF NOT EXISTS `zeus_kiep_hong_tran` (
  `player_id` BIGINT NOT NULL,
  `stage` TINYINT NOT NULL DEFAULT 0,
  `branch` TINYINT NOT NULL DEFAULT 0,
  `fish_counts` VARCHAR(255) NOT NULL DEFAULT '[0,0,0,0,0,0,0,0,0,0]',
  `banh_chung_count` INT NOT NULL DEFAULT 0,
  `boss_sinhle_mask` TINYINT NOT NULL DEFAULT 0,
  `heart_count` INT NOT NULL DEFAULT 0,
  `wedding_guests` TEXT NULL,
  `completed_at` BIGINT NOT NULL DEFAULT 0,
  `reward_claimed` TINYINT NOT NULL DEFAULT 0,
  PRIMARY KEY (`player_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

INSERT IGNORE INTO `item_template` (`id`, `TYPE`, `gender`, `NAME`, `description`, `icon_id`, `part`, `is_up_to_up`, `power_require`) VALUES
(2108, 27, 3, 'Sính Lễ: Ngà Voi Chín Ngà', 'Sính lễ quý hiếm rơi từ Boss ẩn Voi Chín Ngà (cần mặc Cải trang Sơn Tinh hoặc Thủy Tinh). Dùng nộp cho Vua Hùng (#52).', 12315, -1, 1, 0),
(2109, 27, 3, 'Sính Lễ: Cựa Gà Chín Cựa', 'Sính lễ quý hiếm rơi từ Boss ẩn Gà Chín Cựa (cần mặc Cải trang Sơn Tinh hoặc Thủy Tinh). Dùng nộp cho Vua Hùng (#52).', 12316, -1, 1, 0),
(2110, 27, 3, 'Sính Lễ: Hồng Mao Chín Nhánh', 'Sính lễ quý hiếm rơi từ Boss ẩn Ngựa Chín Hồng Mao (cần mặc Cải trang Sơn Tinh hoặc Thủy Tinh). Dùng nộp cho Vua Hùng (#52).', 12317, -1, 1, 0),
(2111, 27, 3, 'Trái Tim Mị Nương', 'Chứng nhận hộ tống thành công Công Chúa Mị Nương qua 3 hành tinh. Thu thập đủ 10 Trái Tim để dựng Rạp Cưới.', 32349, -1, 1, 0),
(2112, 27, 3, 'Thiệp Mời Đám Cưới', 'Thiệp hồng mời bạn bè tới Đảo Kamê chúc phúc lễ cưới Kiếp Hồng Trần. Dùng để xem khu cưới hoặc dịch chuyển nhanh tới Rạp Cưới.', 2988, -1, 1, 0),
(2113, 27, 3, 'Lì Xì Đám Cưới', 'Quà chúc phúc từ Rạp Cưới Vua Hùng. Mở ra nhận Vàng, Ngọc Xanh và Hồng Ngọc.', 6764, -1, 1, 0),
(2114, 27, 3, 'Tín Vật Phu Thê Mị Nương', 'Kỷ vật thiêng liêng chứng nhận đã vượt qua Kiếp Hồng Trần & Cưới Công Chúa Mị Nương. Dùng để mở khóa Đồng Hành / Đệ Tử Mị Nương.', 8933, -1, 0, 0);
