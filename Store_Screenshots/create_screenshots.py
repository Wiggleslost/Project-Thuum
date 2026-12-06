#!/usr/bin/env python3
"""
Create Microsoft Store screenshot mockups for the Thuum Game Launcher app.
Generates professional-looking screenshots at 1920x1080 resolution.
"""

from PIL import Image, ImageDraw, ImageFont
import os

SCREENSHOT_DIR = os.path.dirname(os.path.abspath(__file__))
ASSETS_DIR = os.path.join(os.path.dirname(SCREENSHOT_DIR), "Assets")
OUTPUT_WIDTH = 1920
OUTPUT_HEIGHT = 1080

def create_splash_screenshot():
    """Create Screenshot 1: Splash/Login Screen"""
    print("Creating Screenshot 1: Splash Screen...")
    # Load the splash image
    splash_path = os.path.join(ASSETS_DIR, "thuum-splash.png")
    if os.path.exists(splash_path):
        splash = Image.open(splash_path)
        # Resize to 1920x1080
        splash_resized = splash.resize((OUTPUT_WIDTH, OUTPUT_HEIGHT), Image.Resampling.LANCZOS)
        output_path = os.path.join(SCREENSHOT_DIR, "1_SplashScreen.png")
        splash_resized.save(output_path)
        print(f"✓ Created: {output_path}")
        return True
    return False

def create_game_screenshot(game_name, game_image_file, screenshot_num, caption):
    """Create a game details screenshot with cover image and caption"""
    print(f"Creating Screenshot {screenshot_num}: {game_name}...")
    
    game_image_path = os.path.join(ASSETS_DIR, game_image_file)
    if not os.path.exists(game_image_path):
        print(f"✗ Game image not found: {game_image_path}")
        return False
    
    # Create dark background
    img = Image.new('RGB', (OUTPUT_WIDTH, OUTPUT_HEIGHT), color='#1a1a1a')
    draw = ImageDraw.Draw(img)
    
    # Load and resize game cover image
    game_cover = Image.open(game_image_path)
    
    # Calculate cover size (40% of screen height, maintaining aspect ratio)
    cover_height = int(OUTPUT_HEIGHT * 0.5)
    aspect_ratio = game_cover.width / game_cover.height
    cover_width = int(cover_height * aspect_ratio)
    
    # Resize cover
    game_cover = game_cover.resize((cover_width, cover_height), Image.Resampling.LANCZOS)
    
    # Paste cover in center-left area
    cover_x = 100
    cover_y = (OUTPUT_HEIGHT - cover_height) // 2
    img.paste(game_cover, (cover_x, cover_y))
    
    # Add caption text on the right side
    try:
        # Try to load a nice font, fall back to default
        font_size = 48
        try:
            title_font = ImageFont.truetype("C:\\Windows\\Fonts\\segoeui.ttf", font_size)
        except:
            title_font = ImageFont.load_default()
        
        # Draw semi-transparent caption background
        text_x = cover_x + cover_width + 80
        text_y = OUTPUT_HEIGHT // 2 - 150
        text_width = OUTPUT_WIDTH - text_x - 50
        
        # Draw caption
        lines = caption.split('\n')
        for i, line in enumerate(lines):
            draw.text((text_x, text_y + i * 60), line, fill='#ffffff', font=title_font)
    except Exception as e:
        print(f"Note: Could not add text: {e}")
    
    output_path = os.path.join(SCREENSHOT_DIR, f"{screenshot_num}_{game_name.replace(' ', '')}.png")
    img.save(output_path)
    print(f"✓ Created: {output_path}")
    return True

def main():
    """Generate all store screenshots"""
    print("=" * 60)
    print("Thuum Game Launcher - Microsoft Store Screenshots Generator")
    print("=" * 60)
    print()
    
    # Ensure output directory exists
    os.makedirs(SCREENSHOT_DIR, exist_ok=True)
    
    success_count = 0
    
    # Screenshot 1: Splash Screen (using actual captured image would be ideal)
    if create_splash_screenshot():
        success_count += 1
    
    # Screenshot 2: Login Screen (placeholder - would need actual capture)
    # Skipping for now as we'll use captured screenshots
    
    # Screenshot 3: ESO (Elder Scrolls Online)
    caption_eso = "The Elder Scrolls Online\nMassive Multiplayer RPG\nExplore Tamriel with friends"
    if create_game_screenshot("ElderScrollsOnline", "eso.png", 2, caption_eso):
        success_count += 1
    
    # Screenshot 4: Halo Infinite
    caption_halo = "Halo Infinite\nFPS Action\nMultiplayer Excellence"
    if create_game_screenshot("HaloInfinite", "halo-infinite.png", 3, caption_halo):
        success_count += 1
    
    # Screenshot 5: Starfield
    caption_starfield = "Starfield\nSpace RPG Adventure\nExplore the Galaxy"
    if create_game_screenshot("Starfield", "starfield.png", 4, caption_starfield):
        success_count += 1
    
    print()
    print("=" * 60)
    print(f"Screenshots generated: {success_count} of 4")
    print(f"Output directory: {SCREENSHOT_DIR}")
    print("=" * 60)

if __name__ == "__main__":
    main()
