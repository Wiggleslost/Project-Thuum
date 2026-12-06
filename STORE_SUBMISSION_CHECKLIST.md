# Microsoft Store Submission Checklist

## Pre-Submission Checklist for Microsoft Thuum

Use this checklist to ensure your app meets all Microsoft Store requirements before submission.

---

## ✅ Code & Build Requirements

### Application Code
- [ ] App compiles without errors: `dotnet build -c Release`
- [ ] No compiler warnings
- [ ] All features tested and working
- [ ] Handles errors gracefully
- [ ] Responsive UI (no freezing)
- [ ] Crashes logged properly

### MSIX Package
- [ ] Package.appxmanifest is valid XML
- [ ] All required capabilities declared
- [ ] Version number set correctly (1.0.0.0)
- [ ] Publisher name matches account
- [ ] MSIX builds successfully
- [ ] MSIX size is reasonable (<500 MB)
- [ ] Package can be installed: `Add-AppxPackage`

### Dependencies
- [ ] All NuGet packages resolved
- [ ] No external dependencies (self-contained)
- [ ] .NET 8.0 runtime requirement documented
- [ ] Minimum Windows version set (Build 19041)

---

## 📱 Visual Assets

### Required Images
- [ ] Square44x44Logo.png (44×44 pixels)
  - [ ] PNG format with transparency
  - [ ] Clear at small sizes
  - [ ] Recognizable logo

- [ ] Square150x150Logo.png (150×150 pixels)
  - [ ] PNG format with transparency
  - [ ] Clear and professional
  - [ ] Matches brand identity

- [ ] StoreLogo.png (50×50 pixels)
  - [ ] PNG format with transparency
  - [ ] Store badge size
  - [ ] Visible and professional

- [ ] SplashScreen.png (620×300 pixels)
  - [ ] PNG format
  - [ ] Game launcher themed
  - [ ] High contrast
  - [ ] Centered content

### Store Screenshots
- [ ] 3-9 screenshots prepared
  - [ ] Dimensions: 1920×1080 (16:9)
  - [ ] Format: PNG or JPG
  - [ ] Show key features
  - [ ] Professional quality
  - [ ] No personal information
  - [ ] English captions recommended

### Additional Graphics
- [ ] Logo (300×300) for Store listing
  - [ ] High quality
  - [ ] Professional appearance
  - [ ] PNG format preferred

- [ ] Feature graphic (1920×1080) optional
  - [ ] Showcases app purpose
  - [ ] Eye-catching design
  - [ ] Professional quality

---

## 📝 App Information

### Basic Details
- [ ] App name: "Microsoft Thuum"
  - [ ] Available and unique
  - [ ] No trademarked names (verify)
  - [ ] Clear and descriptive

- [ ] Category selected: Games or Utilities
  - [ ] Appropriate category chosen
  - [ ] Subcategories relevant

- [ ] Description written (100-1000 characters)
  - [ ] Clear and compelling
  - [ ] No marketing hype
  - [ ] Accurate features listed
  - [ ] Spelling and grammar checked
  - [ ] No external links in description

### Detailed Description
- [ ] Full description (up to 10,000 characters)
  - [ ] Feature list included
  - [ ] System requirements stated
  - [ ] Use cases explained
  - [ ] Professional tone
  - [ ] Properly formatted

### Keywords
- [ ] Keywords added (up to 7)
  - Examples: "game", "launcher", "gaming", "library"
  - [ ] Relevant to app
  - [ ] No duplicates
  - [ ] SEO-friendly

---

## 🔐 Privacy & Permissions

### Privacy Policy
- [ ] Privacy policy written and published
  - [ ] URL provided
  - [ ] Covers data collection practices
  - [ ] Explains data usage
  - [ ] Provides opt-out options
  - [ ] GDPR compliant if EU target market

### Permissions Declaration
- [ ] All app capabilities justified:
  - [ ] Internet access (if needed)
  - [ ] File system access (if needed)
  - [ ] Display settings (if needed)
  - [ ] Other capabilities documented

### Data Collection
- [ ] User data handling documented
  - [ ] What data is collected
  - [ ] How it's used
  - [ ] Who has access
  - [ ] How long it's retained
  - [ ] User control over data

---

## 💰 Pricing & Availability

### Pricing
- [ ] Price set:
  - [ ] Free (recommended for initial launch)
  - [ ] Or premium price in USD
  - [ ] Pricing strategy aligned with market

### Availability
- [ ] Markets selected:
  - [ ] At least: US, UK, Canada, Australia
  - [ ] Additional markets considered
  - [ ] Regional pricing configured if needed

### Age Rating
- [ ] Age rating set
  - [ ] IARC questionnaire completed
  - [ ] Accurate rating provided
  - [ ] Age-appropriate content confirmed

### Devices
- [ ] Target devices selected:
  - [ ] PC (Desktop/Laptop) - required
  - [ ] Xbox (if applicable)
  - [ ] HoloLens (if applicable)
  - [ ] Minimum build specified: 19041

---

## 🧪 Testing

### Local Testing (Pre-Submission)
- [ ] Installed and launched successfully
- [ ] All UI elements visible
- [ ] Touch/keyboard input works
- [ ] Game library loads correctly
- [ ] Search functionality works
- [ ] Settings panel functional
- [ ] No crashes during testing
- [ ] Dark mode displays correctly
- [ ] Window resize works
- [ ] Memory usage reasonable

### Compatibility Testing
- [ ] Tested on Windows 10 (Build 19041+)
- [ ] Tested on Windows 11
- [ ] Tested on different screen resolutions:
  - [ ] 1024×768 (minimum)
  - [ ] 1366×768 (common)
  - [ ] 1920×1080 (recommended)
  - [ ] 2560×1440 (high-res)

### Performance Testing
- [ ] Startup time <5 seconds
- [ ] Memory usage <200 MB idle
- [ ] Smooth UI response
- [ ] No lag during interactions
- [ ] Game listing loads quickly
- [ ] Search performs acceptably

### Edge Cases
- [ ] Empty game list handled
- [ ] Invalid game paths handled
- [ ] Network errors handled gracefully
- [ ] Corrupted data handled
- [ ] Permission denial handled

---

## ✍️ Submission Information

### Developer Account
- [ ] Microsoft Developer Account created
  - [ ] Email confirmed
  - [ ] Identity verified
  - [ ] Payment method added
  - [ ] Developer agreement accepted

### Publisher Identity
- [ ] Publisher name: "Thuum Development Team"
  - [ ] Matches legal entity
  - [ ] Professional appearance
  - [ ] Contact information available

### Support & Contact
- [ ] Support email provided
  - [ ] Email monitored regularly
  - [ ] Support policy documented
  - [ ] Response time SLA set
  - [ ] Escalation process defined

- [ ] Support website URL (optional)
  - [ ] Professional appearance
  - [ ] Responsive design
  - [ ] Clear contact information

### Legal Information
- [ ] Terms of Service (optional but recommended)
  - [ ] Written and published
  - [ ] Clear usage restrictions
  - [ ] Liability disclaimers

- [ ] End User License Agreement (EULA) (optional)
  - [ ] Professional language
  - [ ] Clear terms stated

---

## 📋 Certification Preparation

### Certification Notes
- [ ] Submission notes written:
  - [ ] Clear app purpose
  - [ ] Instructions for testing
  - [ ] Any special requirements
  - [ ] Known limitations documented
  - [ ] Testing accounts if needed
  - [ ] Example game paths

### Content Rating
- [ ] IARC questionnaire completed
  - [ ] Accurate content descriptions
  - [ ] Age-appropriate rating
  - [ ] All content types disclosed
  - [ ] Violence/language assessed
  - [ ] In-app purchases disclosed

### Reserved Words
- [ ] No reserved Microsoft product names used
  - [ ] "Windows" in name verified
  - [ ] Other trademarked terms checked
  - [ ] Approval obtained if needed

---

## 🚀 Final Checks (Day Before Submission)

### Code Review
- [ ] Code reviewed for:
  - [ ] Security vulnerabilities
  - [ ] Performance issues
  - [ ] Memory leaks
  - [ ] Error handling
  - [ ] Best practices

### Documentation Review
- [ ] All descriptions proofread
  - [ ] No typos
  - [ ] Grammar correct
  - [ ] Tone professional
  - [ ] Accurate information

### Asset Quality
- [ ] All images reviewed:
  - [ ] High quality and professional
  - [ ] Correct dimensions
  - [ ] Properly formatted
  - [ ] No artifacts or compression

### Compliance Review
- [ ] Store policies reviewed:
  - [ ] Content policies met
  - [ ] Privacy requirements met
  - [ ] No prohibited content
  - [ ] No malware/security issues
  - [ ] No ads/banners (unless disclosed)

---

## ✅ Submission Checklist

### Before Clicking "Submit"
- [ ] All required fields completed
- [ ] No validation errors shown
- [ ] No warnings ignored
- [ ] Screenshots uploaded (minimum 3)
- [ ] Package uploaded successfully
- [ ] Package validation passed
- [ ] Privacy policy accepted
- [ ] Agreement terms accepted

### After Submission
- [ ] Confirmation received
- [ ] Submission ID noted: ______________
- [ ] Tracking in Partner Center verified
- [ ] Email confirmation received
- [ ] Support email ready for responses

---

## 📊 Post-Submission Tracking

### Monitoring Progress
- [ ] Check Partner Center daily
  - [ ] Status: In Certification / Submitted / Approved / Rejected
  - [ ] Certification notes read
  - [ ] Timeline: typically 1-3 business days

### If Rejected
- [ ] Read rejection reasons carefully
- [ ] Note required changes
- [ ] Update code/assets as needed
- [ ] Resubmit with detailed notes
- [ ] Maximum 2-3 rejections (then escalate to support)

### If Approved
- [ ] 🎉 Celebrate!
- [ ] Monitor initial reviews and ratings
- [ ] Respond to user feedback
- [ ] Plan first update (improvements, bug fixes)
- [ ] Consider marketing/announcements

---

## 📈 Post-Launch Activities

### First Week
- [ ] Monitor app ratings and reviews
- [ ] Respond to user feedback
- [ ] Address any immediate issues
- [ ] Check crash reports in Partner Center
- [ ] Monitor telemetry data

### Ongoing Maintenance
- [ ] Plan regular updates (quarterly)
- [ ] Monitor user reviews monthly
- [ ] Track app analytics
- [ ] Plan new features
- [ ] Keep dependencies updated
- [ ] Security updates as needed

### Growth Strategy
- [ ] Encourage ratings and reviews
- [ ] Respond positively to feedback
- [ ] Fix bugs promptly
- [ ] Add requested features
- [ ] Engage with community
- [ ] Market app effectively

---

## 📞 Support Resources

### During Submission
- Partner Center Help: https://partner.microsoft.com/support
- Store Policies: https://learn.microsoft.com/en-us/windows/apps/publish/store-policies/
- Certification FAQ: https://learn.microsoft.com/en-us/windows/apps/publish/certification-faq

### Common Issues & Solutions
- **Rejected for security**: Review data handling and permissions
- **Rejected for content**: Verify IARC rating accuracy
- **Certification timeout**: Check if app responds to store commands
- **Performance issues**: Optimize startup time and memory usage

---

## ✨ Success Tips

✅ **Be Detailed** - More info = better certification
✅ **Be Honest** - Accurate descriptions and ratings
✅ **Be Professional** - Quality screenshots and descriptions
✅ **Be Responsive** - Answer certification questions quickly
✅ **Be Patient** - Certification takes 1-3 days
✅ **Be Proactive** - Fix issues before launch

---

## 📄 Document Status

| Item | Status |
|------|--------|
| **Document** | Microsoft Store Submission Checklist |
| **Version** | 1.0 |
| **Last Updated** | November 28, 2026 |
| **Completeness** | 100% |

---

**Use this checklist to ensure your app meets all Microsoft Store requirements. Good luck with your submission! 🚀**
