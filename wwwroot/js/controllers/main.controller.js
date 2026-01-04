'use strict';

angular.module('requestApp')
  .controller('MainCtrl', ['$scope', '$location', 'AuthService', function($scope, $location, AuthService) {
    function syncUser() {
      $scope.currentUser = AuthService.getUser();
    }

    $scope.isAuthenticated = function() {
      return !!$scope.currentUser;
    };

    $scope.logout = function() {
      AuthService.clear();
      syncUser();
      $location.path('/login');
    };

    $scope.$on('$routeChangeStart', function(event, next) {
      syncUser();
      if (!$scope.currentUser && next && next.originalPath !== '/login') {
        $location.path('/login');
      }
    });

    syncUser();
  }]);
