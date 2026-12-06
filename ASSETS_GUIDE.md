# Microsoft Thuum - Visual Assets Guide

## Required Assets for MSIX/Microsoft Store

This document provides specifications for all required visual assets for the Microsoft Thuum game launcher.

### Asset Specifications

#### 1. Square44x44Logo.png
- **Dimensions**: 44x44 pixels
- **Format**: PNG with transparency
- **Purpose**: Application taskbar/notification icon
- **Design**: Simplified logo that remains recognizable at small sizes
- **DPI**: 100% (1.0x scale)

#### 2. Square150x150Logo.png
- **Dimensions**: 150x150 pixels
- **Format**: PNG with transparency
- **Purpose**: Start menu tile, app store listing thumbnail
- **Design**: Medium-sized logo with app branding
- **DPI**: 100% (1.0x scale)

#### 3. StoreLogo.png
- **Dimensions**: 50x50 pixels
- **Format**: PNG with transparency
- **Purpose**: Microsoft Store app badge/icon
- **Design**: Minimal, recognizable logo
- **Color**: Should match your brand colors

#### 4. SplashScreen.png
- **Dimensions**: 620x300 pixels
- **Format**: PNG
- **Purpose**: App splash screen on launch
- **Design**: Game launcher theme, centered content
- **Background**: Recommended dark background (#202020 or similar)

### Design Guidelines

#### Color Scheme (Recommended)
- **Primary**: Dark Blue/Purple (#1A1A2E)
- **Secondary**: Neon Blue/Cyan (#0F3460 or #E94560)
- **Accent**: Gold/Yellow (#FFD60A)
- **Text**: White (#FFFFFF)
- **Background**: Dark Gray (#202020)

#### Design Tips
1. **Scalability**: Logos should work at multiple sizes
2. **Transparency**: Use PNG transparency for better integration
3. **Contrast**: Ensure high contrast for visibility at small sizes
4. **Branding**: Maintain consistent branding across all assets
5. **Platform Native**: Follow Windows design guidelines (Fluent Design)

### Creating Assets (Recommended Tools)

#### Option 1: Adobe XD / Photoshop
- Professional design tools
- Precise sizing and exporting
- Layer management

#### Option 2: Figma (Free)
- Cloud-based design
- Multiple artboards for different sizes
- Easy asset export

#### Option 3: GIMP (Free, Open Source)
- Free alternative to Photoshop
- Good for basic image editing
- Supports PNG export with transparency

#### Option 4: Canva (Online)
- Simple, template-based design
- Quick asset generation
- Good for non-designers

### Asset Placement

Place all assets in the `Assets/` directory:

```
ThuumLauncher/
├── Assets/
│   ├── Square44x44Logo.png
│   ├── Square150x150Logo.png
│   ├── StoreLogo.png
│   └── SplashScreen.png
```

### Auto-Generation Alternative

If you don't have design tools, you can:

1. **Use Online Logo Makers**:
   - Looka.com
   - Canva.com
   - Designevo.com

2. **Generate Placeholder Assets** (using PowerShell + ImageMagick):
   ```powershell
   # Install ImageMagick via Chocolatey
   choco install imagemagick -y
   
   # Generate simple colored squares
   magick -size 44x44 xc:"#1A1A2E" .\Assets\Square44x44Logo.png
   magick -size 150x150 xc:"#1A1A2E" .\Assets\Square150x150Logo.png
   magick -size 50x50 xc:"#E94560" .\Assets\StoreLogo.png
   magick -size 620x300 xc:"#202020" .\Assets\SplashScreen.png
   ```

### Brand Logo Recommendations

For "Microsoft Thuum" branding, consider:
- **Thuum** = "Voice" in Elder Scrolls universe
- **Logo Concept**: Sound waves, dragon silhouette, mystical energy
- **Style**: Modern, tech-forward, gaming-focused

### Scaling Strategy

Modern Windows supports multiple DPI scales. For production, consider providing:

```
Square44x44Logo.scale-100.png       (44x44)
Square44x44Logo.scale-125.png       (55x55)
Square44x44Logo.scale-150.png       (66x66)
Square44x44Logo.scale-200.png       (88x88)

Square150x150Logo.scale-100.png     (150x150)
Square150x150Logo.scale-125.png     (188x188)
Square150x150Logo.scale-150.png     (225x225)
Square150x150Logo.scale-200.png     (300x300)
```

**Current Configuration**: Uses 100% scale only
**Production Recommended**: Include 100%, 150%, 200% scales

### Microsoft Store Requirements

For Store submission, additionally prepare:

1. **App Screenshots** (3-9 required)
   - Dimensions: 1920x1080 (16:9)
   - Format: PNG or JPG
   - Content: Show key features

2. **Logo** (for Store listing)
   - Dimensions: 300x300 pixels
   - Format: PNG
   - Background: Optional (transparency recommended)

3. **Feature Graphic**
   - Dimensions: 1920x1080
   - Format: PNG or JPG
   - Shows main app features

4. **Promotional Artwork**
   - Various sizes available
   - Optional but recommended
   - Increases visibility

### Next Steps

1. Design your assets using recommended tools
2. Export at specified dimensions
3. Save as PNG with transparency
4. Place in `Assets/` directory
5. Rebuild MSIX package
6. Test app appearance
7. Submit to Microsoft Store

---

**Note**: Current MSIX package expects assets in the `Assets/` directory. Update paths in `Package.appxmanifest` if you organize assets differently.
