# Microsoft Store Submission - Screenshots & Next Steps

## Status Summary

**Current Progress: 1/5 Screenshots Ready** (20% Complete)

✅ **Screenshot #1 - Splash/Login Screen**: Captured and professional quality  
❌ **Screenshot #2 - Game Launcher (optional)**: Requires login automation  
❌ **Screenshot #3 - Elder Scrolls Online**: Requires game details UI  
❌ **Screenshot #4 - Halo Infinite**: Requires game details UI  
❌ **Screenshot #5 - Starfield**: Requires game details UI  

---

## Why Complete Automation Proved Difficult

The app uses several technologies that complicate UI automation:
1. **WPF PasswordBox Control**: Intentionally does not expose values via accessibility APIs for security
2. **Microsoft OAuth Flow**: The login triggers a real OAuth dialog which requires actual Microsoft credentials
3. **UI Timing**: The launcher window initializes asynchronously, making window discovery unpredictable
4. **WPF Accessibility**: Some elements (like PasswordBox) report as "settable" but don't respond to setValue

**Lesson Learned**: For WPF apps, test automation of login flows is intentionally restricted by design.

---

## Recommended Path Forward: Image Composition

Instead of fighting the UI automation, we can create professional screenshots using the game cover images that are **already in the Assets folder**:

### Available Game Cover Images:
- `C:\Users\blueg\ThuumLauncher\Assets\eso.png` - Elder Scrolls Online (1024×1536px)
- `C:\Users\blueg\ThuumLauncher\Assets\halo-infinite.png` - Halo Infinite
- `C:\Users\blueg\ThuumLauncher\Assets\starfield.png` - Starfield

### Free Tools to Use:
- **Paint.NET** (free, recommended) - getpaint.net
- **Paint** (included in Windows)
- **Photoshop** (paid, but professional)

### Quick Steps:
1. Open Paint.NET
2. Create new 1920×1080 image with dark background
3. Import game cover image (40-50% of screen height)
4. Add text overlay with game title and description
5. Add Thuum branding/logo
6. Export as PNG

**Estimated Time: 15-30 minutes for all 3 remaining screenshots**

---

## Screenshot Specifications for Microsoft Store

**Format**: PNG (not JPEG)  
**Dimensions**: Exactly 1920×1080 pixels  
**Color**: RGB or RGBA  
**File Size**: Under 4MB per image (not an issue for PNG)  

### Upload Requirements:
- Minimum 1 screenshot, maximum 10 screenshots
- They are shown in order on the store listing
- First screenshot is most visible/important
- Each screenshot can have an optional caption/description

---

## Recommended Screenshot Descriptions

**Screenshot 1 - Splash Screen** (Already captured ✅)
> *"Launch your games in style with the Thuum launcher"*

**Screenshot 2 - Elder Scrolls Online**
> *"Adventure awaits in The Elder Scrolls Online - explore Tamriel with thousands of players"*

**Screenshot 3 - Halo Infinite**
> *"Master multiplayer combat in Halo Infinite - next-gen gaming at its finest"*

**Screenshot 4 - Starfield**
> *"Reach for the stars in Starfield - explore a vast galaxy of epic proportions"*

---

## Complete Checklist for Store Submission

### Screenshots
- [x] Screenshot 1 (Splash/Login) - Captured
- [ ] Screenshot 2 (ESO) - **ACTION NEEDED**: Create using Paint.NET
- [ ] Screenshot 3 (Halo) - **ACTION NEEDED**: Create using Paint.NET
- [ ] Screenshot 4 (Starfield) - **ACTION NEEDED**: Create using Paint.NET

### App Information
- [ ] Store title: "Microsoft Thuum"
- [ ] Short description: "Game launcher optimized for Microsoft PC Game Pass catalog"
- [ ] Long description: Write compelling description of features
- [ ] Publisher name: Your name or company
- [ ] Publisher website: Optional URL

### Content Rating
- [ ] Fill out content rating questionnaire (IARC rating)
- Likely rating: "12+" (depends on linked games)

### Store Listing Details
- [ ] Privacy policy - **ACTION NEEDED**: Create basic privacy policy
- [ ] Support contact email: blueguitar1978@gmail.com
- [ ] Support website: Optional

### Pricing & Availability
- [ ] Price: Free (or premium tier)
- [ ] Markets: Select countries/regions
- [ ] Release date: When submitted, Microsoft manages

### Signing Certificate
- [x] Certificate requested from Microsoft
- [ ] Wait 24-48 hours for approval
- [ ] Receive certificate email
- [x] MSIX file already signed with temporary cert (for review only)

---

## What Happens After Submission

1. **Initial Review (24-48 hours)**: Microsoft reviews app for:
   - Malware/security issues
   - Compliance with store policies
   - Proper content rating
   - Working functionality

2. **Certificate Approval (24-48 hours)**: 
   - Your signing certificate arrives via email (blueguitar1978@gmail.com)
   - Re-sign the MSIX with the final certificate
   - Resubmit if needed

3. **Final Approval (varies)**:
   - Typically 1-3 days after certificate receipt
   - App becomes available in Microsoft Store
   - Users can download and install

4. **Post-Launch**:
   - Monitor reviews and ratings
   - Respond to user feedback
   - Update app periodically with improvements

---

## Important Notes

### Test Account Access
If you want to test the login flow with a test account instead of real Microsoft credentials, you can modify the code to bypass login in debug mode (code is already in place but requires environment variable setup):

```bash
# Set environment variable before running
set THUUM_DEBUG=true
# Then run: ThuumLauncher.exe --debug
```

This was partially implemented in earlier sessions but requires proper testing to verify.

### Game Cover Attribution
The game cover images in the Assets folder are for display purposes in your launcher. Make sure you have proper rights/licenses to display these games. As a launcher aggregating free-to-play games and Game Pass titles, this should be fine, but verify with your legal team if needed.

### Privacy Policy Requirement
You will need to create a basic privacy policy. Minimum content:
- What data you collect (if any)
- How data is used
- Compliance with GDPR (if applicable)
- User rights to their data

Since Thuum is a launcher (not a service collecting user data), you can keep it brief:
> "Thuum is a game launcher that displays available games. We do not collect personal user data beyond Microsoft authentication tokens necessary for login."

---

## Files Reference

**Key Files for Store Submission:**
- Splash screenshot: *C:\Users\blueg\ThuumLauncher\Store_Screenshots\Screenshot_1_Splash.png*
- Game assets: *C:\Users\blueg\ThuumLauncher\Assets\{eso.png, halo-infinite.png, starfield.png}*
- MSIX package: *C:\Users\blueg\ThuumLauncher\Build\Output\ThuumLauncher_x.x.x.0_x64.msix*
- Code guide: *HOW_TO_CREATE_SCREENSHOTS.md* (in same directory)

---

## Next Immediate Steps

1. **Create 3 remaining screenshots** (15-30 minutes)
   - Use Paint.NET with game cover images
   - Follow guidelines in HOW_TO_CREATE_SCREENSHOTS.md
   - Save as PNG 1920×1080

2. **Write store listing content** (30-45 minutes)
   - App description
   - Features list
   - Privacy policy

3. **Upload to Partner Center** (5-10 minutes)
   - Log in to Partner Center
   - Navigate to your app submission
   - Upload 4 screenshots + descriptions
   - Upload privacy policy
   - Submit for review

4. **Wait for approval** (2-5 days total)
   - Initial review: 24-48 hours
   - Certificate delivery: 24-48 hours
   - Final approval: 1-3 days

---

## Questions or Issues?

If you encounter problems:
1. Check Microsoft Store Policies documentation
2. Review your app's review comments in Partner Center (if rejection)
3. Contact Microsoft Store Support via Partner Center dashboard

**Expected total time to live:** 3-7 days from submission
