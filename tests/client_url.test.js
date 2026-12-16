const assert = require("node:assert/strict");
const fs = require("node:fs");
const vm = require("node:vm");

const source = fs.readFileSync("admin/app.js", "utf8");
const match = source.match(/function clientSiteUrl\(\) \{[\s\S]*?\n\}/);
assert.ok(match, "client URL helper is present");

function resolve(href, configured) {
  const context = { URL, window: { location: { href } }, state: { clientUrl: configured } };
  vm.createContext(context);
  return vm.runInContext(`${match[0]}\nclientSiteUrl()`, context);
}

assert.equal(resolve("http://localhost:8081/", ""), "http://localhost:8080/");
assert.equal(resolve("http://192.0.2.2:8081/", ""), "http://192.0.2.2:8080/");
assert.equal(resolve("https://site.example/admin/", ""), "https://site.example/");
assert.equal(resolve("https://admin.example/", "https://client.example/"), "https://client.example/");
console.log("Client portal URL cases: passed");
