// What the game tells the web page around it: Assets/WebGLTemplates/FairShare/index.html.
mergeInto(LibraryManager.library, {
  // The loading screen comes before the game can read its own PlayerPrefs.
  TellPageLanguage: function (russian) {
    try { localStorage.setItem('fair-share.language', russian ? 'ru' : 'en'); } catch (e) { }
  }
});
