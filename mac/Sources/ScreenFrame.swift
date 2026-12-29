import SwiftUI

/// A red frame around the chosen screen, so that the user sees which one it is. Clicks pass through it.
@MainActor
final class ScreenFrame {
    private var window: NSWindow?

    /// Shows the frame on this screen, or hides it.
    func show(on screen: NSScreen?) {
        guard let screen else {
            window?.close()
            window = nil
            return
        }
        let window = self.window ?? makeWindow()
        self.window = window
        window.setFrame(screen.frame, display: true)
        window.orderFrontRegardless()
    }

    private func makeWindow() -> NSWindow {
        let window = NSWindow(contentRect: .zero, styleMask: .borderless, backing: .buffered, defer: false)
        window.isReleasedWhenClosed = false
        window.isOpaque = false
        window.backgroundColor = .clear
        window.hasShadow = false
        window.ignoresMouseEvents = true
        window.level = .screenSaver
        window.collectionBehavior = [.canJoinAllSpaces, .fullScreenAuxiliary, .stationary]
        window.contentView = NSHostingView(rootView: Rectangle().strokeBorder(Color.record, lineWidth: 8).ignoresSafeArea())
        return window
    }
}
