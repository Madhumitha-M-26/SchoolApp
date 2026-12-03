module.exports = function (config) {
  config.set({
    frameworks: ['jasmine'],
    files: ['node_modules/angular/angular.js', 'node_modules/angular-mocks/angular-mocks.js',
            '../SchoolApi/wwwroot/js/app.js', 'specs/*.spec.js'],
    browsers: ['ChromeHeadless'], singleRun: true
  });
};
