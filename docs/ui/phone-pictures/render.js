// Turns the SVG files of this folder into PNG files. Run: node render.js <folder for the PNG files>
const { chromium } = require('playwright');
const fs = require('fs'), path = require('path');
(async () => {
  const browser = await chromium.launch();
  const page = await browser.newPage({ viewport: { width: 256, height: 256 } });
  for (const file of fs.readdirSync(__dirname).filter(f => f.endsWith('.svg'))) {
    await page.setContent('<style>body{margin:0}svg{display:block}</style>' + fs.readFileSync(path.join(__dirname, file), 'utf8'));
    await page.screenshot({ path: path.join(process.argv[2], file.replace('.svg', '.png')), omitBackground: true });
  }
  await browser.close();
})();
