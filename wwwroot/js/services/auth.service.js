'use strict';

angular.module('requestApp')
  .factory('AuthService', ['$window', function($window) {
    const storageKey = 'requestAppUser';

    return {
      saveUser: function(user) {
        $window.localStorage.setItem(storageKey, angular.toJson(user));
      },
      getUser: function() {
        const raw = $window.localStorage.getItem(storageKey);
        return raw ? angular.fromJson(raw) : null;
      },
      clear: function() {
        $window.localStorage.removeItem(storageKey);
      },
      isAuthenticated: function() {
        return !!this.getUser();
      }
    };
  }]);
