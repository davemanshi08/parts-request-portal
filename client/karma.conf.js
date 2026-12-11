// Karma config with a headless Chrome launcher that also works in CI containers.
module.exports = function (config) {
  config.set({
    basePath: '',
    frameworks: ['jasmine', '@angular-devkit/build-angular'],
    plugins: [
      require('karma-jasmine'),
      require('karma-chrome-launcher'),
      require('karma-jasmine-html-reporter'),
      require('karma-coverage'),
      require('@angular-devkit/build-angular/plugins/karma'),
    ],
    customLaunchers: {
      ChromeHeadlessCI: { base: 'ChromeHeadless', flags: ['--no-sandbox', '--disable-gpu'] },
    },
    coverageReporter: { dir: require('path').join(__dirname, './coverage'), reporters: [{ type: 'text-summary' }, { type: 'lcovonly' }] },
    reporters: ['progress', 'kjhtml'],
    browsers: ['ChromeHeadlessCI'],
    restartOnFileChange: true,
  });
};
