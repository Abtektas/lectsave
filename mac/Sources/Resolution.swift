import AppKit

/// How large the video is, named by its height. Every size is 16:9.
enum Resolution: Int, Identifiable {
    case p720 = 720, p1080 = 1080, p1440 = 1440, p2160 = 2160

    /// Sharp enough for text, and it plays everywhere.
    static let usual = p1080

    var id: Int { rawValue }
    var height: Int { rawValue }
    var width: Int { rawValue * 16 / 9 }

    var name: String {
        switch self {
        case .p720: T("720p (smaller file)", "720p (küçük dosya)")
        case .p1080: T("1080p (recommended)", "1080p (önerilen)")
        case .p1440: "1440p (2K)"
        case .p2160: "2160p (4K)"
        }
    }

    /// The sizes that make sense for a screen. Larger ones than the screen itself would only make larger files.
    static func choices(for screen: CGDirectDisplayID?) -> [Resolution] {
        let mode = screen.flatMap(CGDisplayCopyDisplayMode)
        return [p720, p1080, p1440, p2160].filter {
            $0.height <= usual.height || (mode?.pixelHeight ?? 0) >= $0.height || (mode?.pixelWidth ?? 0) >= $0.width
        }
    }

    /// The size the user picked last. It stays the choice even while a smaller screen does not offer it.
    static var preferred: Resolution {
        get { Resolution(rawValue: UserDefaults.standard.integer(forKey: "Resolution")) ?? usual }
        set { UserDefaults.standard.set(newValue.rawValue, forKey: "Resolution") }
    }
}
