// What the web version asks the browser for. Browser.cs calls it.
var KingBrowser = {
  $King: {
    overlay: null,

    // Shows a box over the game with a text to copy, or an empty one where to paste. The buttons are of the page, and not of
    // the game, because browsers only let a real press touch the clipboard, and phones only open their keyboard for it.
    open: function (title, text, action, back, onAccept, note, copied) {
      King.close();
      var overlay = document.createElement('div');
      overlay.style.cssText = 'position:fixed;inset:0;z-index:1000;display:flex;align-items:center;justify-content:center;' +
        'background:rgba(43,29,27,.7);font-family:Nunito,"Trebuchet MS",sans-serif;font-weight:800;color:#2b1d1b';
      var panel = document.createElement('div');
      panel.style.cssText = 'box-sizing:border-box;width:min(520px,92vw);max-height:94vh;overflow:auto;padding:16px;border-radius:16px;' +
        'background:#fff3d6;border:4px solid #2b1d1b;display:flex;flex-direction:column;gap:12px';
      var heading = document.createElement('div');
      heading.textContent = title;
      heading.style.cssText = 'font-size:20px;text-align:center';
      var box = document.createElement('textarea');
      box.value = text || '';
      box.readOnly = !onAccept;
      box.spellcheck = false;
      box.setAttribute('autocapitalize', 'off');
      box.setAttribute('autocomplete', 'off');
      box.setAttribute('aria-label', title);
      // Under 16 pixels, an iPhone zooms the whole page in.
      box.style.cssText = 'box-sizing:border-box;width:100%;height:min(120px,30vh);font:16px monospace;resize:none;border-radius:8px;' +
        'border:3px solid #2b1d1b;padding:8px;user-select:text;-webkit-user-select:text';
      var row = document.createElement('div');
      row.style.cssText = 'display:flex;gap:12px';
      var button = function (label, color, press) {
        var made = document.createElement('button');
        made.type = 'button';
        made.textContent = label;
        made.style.cssText = 'flex:1;min-height:48px;font:inherit;font-size:18px;color:' + (color === '#fff3d6' ? '#2b1d1b' : '#fff') +
          ';background:' + color + ';border:3px solid #2b1d1b;border-radius:12px';
        made.onclick = press;
        row.appendChild(made);
        return made;
      };
      button(back, '#fff3d6', King.close);
      var main = button(action, '#c93a2e', function () {
        if (onAccept) {
          var answer = box.value;
          King.close();
          onAccept(answer);
          return;
        }
        var copy = function () {
          box.focus();
          box.setSelectionRange(0, box.value.length);
          var done = function () {
            main.textContent = '\u2713';
            said.textContent = copied || '';
          };
          var older = function () {
            try { if (document.execCommand('copy')) done(); } catch (e) { }
          };
          if (navigator.clipboard && navigator.clipboard.writeText)
            navigator.clipboard.writeText(box.value).then(done, older);
          else
            older();
        };
        // The list of apps of a phone, such as its notes or WhatsApp. The page that holds the game has to allow it, and then
        // canShare says so. If the player closes the list without choosing, nothing is copied.
        var shared = { text: note };
        if (note && King.isMobile() && navigator.share && navigator.canShare && navigator.canShare(shared))
          navigator.share(shared).catch(function (e) { if (e.name !== 'AbortError') copy(); });
        else
          copy();
      });
      var said = document.createElement('div');
      said.setAttribute('role', 'status');
      said.style.cssText = 'font-size:16px;text-align:center';
      // The game listens to the whole page, and would take what the player writes here as shortcuts.
      ['keydown', 'keyup', 'keypress', 'mousedown', 'mouseup', 'mousemove', 'touchstart', 'touchmove', 'touchend', 'wheel', 'paste'].forEach(function (type) {
        overlay.addEventListener(type, function (e) {
          e.stopPropagation();
          if (type === 'keydown' && e.key === 'Escape')
            King.close();
        });
      });
      panel.append(heading, box, row);
      if (copied)
        panel.appendChild(said);
      overlay.appendChild(panel);
      // In full screen the game is all that can be seen, and the box would stay behind it.
      if (document.fullscreenElement)
        document.exitFullscreen();
      document.body.appendChild(overlay);
      King.overlay = overlay;
      if (onAccept)
        box.focus();
    },

    // A recent iPad says that it is a Mac.
    isApple: function () {
      return /iPhone|iPad|iPod/.test(navigator.userAgent) || /Macintosh/.test(navigator.userAgent) && navigator.maxTouchPoints > 1;
    },

    isMobile: function () {
      return King.isApple() || /Android/.test(navigator.userAgent);
    },

    close: function () {
      if (King.overlay)
        King.overlay.remove();
      King.overlay = null;
    },
  },

  // Null when there is nothing, or when the browser does not let the page keep anything.
  KingRead: function (key) {
    try {
      var value = localStorage.getItem(UTF8ToString(key));
      return value === null ? 0 : stringToNewUTF8(value);
    } catch (e) {
      return 0;
    }
  },

  KingWrite: function (key, value) {
    try {
      localStorage.setItem(UTF8ToString(key), UTF8ToString(value));
      return 1;
    } catch (e) {
      return 0;
    }
  },

  KingLanguages__deps: ['$stringToNewUTF8'],
  KingLanguages: function () {
    var all = navigator.languages && navigator.languages.length ? navigator.languages : [navigator.language || ''];
    return stringToNewUTF8(all.join(','));
  },

  // An iPhone or an iPad whose browser forgets what a game inside another page keeps.
  KingMayForget__deps: ['$King'],
  KingMayForget: function () {
    return King.isApple() && window.self !== window.top ? 1 : 0;
  },

  KingShowText__deps: ['$King'],
  KingShowText: function (title, text, action, back, note, copied) {
    King.open(UTF8ToString(title), UTF8ToString(text), UTF8ToString(action), UTF8ToString(back), null, UTF8ToString(note), UTF8ToString(copied));
  },

  KingAskText__deps: ['$King', '$stringToNewUTF8', 'free'],
  KingAskText: function (title, action, back, answered) {
    King.open(UTF8ToString(title), '', UTF8ToString(action), UTF8ToString(back), function (answer) {
      var pointer = stringToNewUTF8(answer);
      {{{ makeDynCall('vi', 'answered') }}}(pointer);
      _free(pointer);
    });
  },

  // A phone may close the game at any time after the player leaves it, and would cut a normal question short.
  KingSendLast: function (address, text) {
    try {
      navigator.sendBeacon(UTF8ToString(address), UTF8ToString(text));
    } catch (e) { }
  },

  KingIsShowing__deps: ['$King'],
  KingIsShowing: function () {
    return King.overlay ? 1 : 0;
  },
};

KingBrowser.KingRead__deps = ['$stringToNewUTF8'];
mergeInto(LibraryManager.library, KingBrowser);
