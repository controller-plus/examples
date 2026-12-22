import test from "node:test";
import assert from "node:assert/strict";
import {SidePicker} from "../src/picker.mjs";
import {NEUTRAL} from "../src/controls.mjs";
const phone = {id:"p1",name:"River",source:"phone"};
const pad = {id:"pad1",name:"Controller",source:"gamepad"};
const axis = x => ({...NEUTRAL(),axes:[x,0,0,0]});
test("keyboard starts ready, a phone and hardware pad take separate sides",()=>{
  const p=new SidePicker();assert.equal(p.ready,true);p.join(phone);p.join(pad);
  assert.deepEqual(p.sides,["p1","pad1"]);p.join(pad);assert.equal(p.devices.size,4);
  p.update("pad1",axis(-.86));assert.deepEqual(p.sides,["p1","pad1"]);
  assert.equal(p.optionsFor(0).some(d=>d.id==="pad1"),false);
  assert.equal(p.choose(0,"pad1"),false);
  p.swap();p.update("pad1",axis(.90));assert.deepEqual(p.sides,["pad1","p1"]);
  const press=NEUTRAL();press.buttons[2]=1;p.update("pad1",press);p.update("pad1",press);
  assert.deepEqual(p.sides,["p1","pad1"]);
});
test("a manual choice survives new devices, and a controller cannot occupy two sides",()=>{
  const p=new SidePicker();p.choose(0,"keys:wasd");p.join(phone);p.join(pad);
  assert.deepEqual(p.sides,["keys:wasd","p1"]);assert.equal(p.choose(0,"p1"),false);assert.deepEqual(p.sides,["keys:wasd","p1"]);p.swap();assert.deepEqual(p.sides,["p1","keys:wasd"]);
  p.cycle(1,-1);assert.notEqual(...p.sides);assert.equal(p.choose(1,"missing"),false);
});
test("no phantom keyboard, no takeover in play, pause on unplug, neutral until fresh input",()=>{
  const p=new SidePicker({keyboard:false});p.join(phone);assert.equal(p.start(),false);
  p.join(pad);assert.equal(p.start(),true);p.join({id:"p3",name:"Guest"});
  assert.equal(p.choose(0,"p3"),false);p.swap();p.update("p1",axis(1));
  assert.equal(p.input(0).axes[0],1);assert.deepEqual(p.sides,["p1","pad1"]);
  p.leave("p3");assert.equal(p.playing,true);p.leave("p1");assert.equal(p.playing,false);
  assert.deepEqual(p.input(0),NEUTRAL());p.join(phone);assert.equal(p.ready,true);assert.deepEqual(p.input(0),NEUTRAL());
});
test("bottom face button starts once, release required before a second start",()=>{
  const p=new SidePicker();p.join(phone);const a=NEUTRAL();a.buttons[0]=1;
  p.update("p1",a);assert.equal(p.playing,true);
  p.reopen();p.update("p1",a);assert.equal(p.playing,false);
  p.update("p1",NEUTRAL());p.update("p1",a);assert.equal(p.playing,true);
});

test("the second phone takes an open keyboard side after swap, even during play",()=>{
  const p = new SidePicker();
  p.join(phone);
  p.swap();
  assert.equal(p.get(1).id,phone.id);
  assert.equal(p.isOpen(0),true);
  assert.equal(p.start(),true);
  p.join({id:"p2",source:"phone",name:"Drew"});
  assert.deepEqual(p.sides,["p2","p1"]);
  assert.equal(p.playing,true);
  assert.equal(p.isOpen(0),false);
});
test("stick movement never trades sides, an explicit swap leaves room for a late pad",()=>{
  const p=new SidePicker();p.join(phone);p.update(phone.id,axis(1));assert.equal(p.sides[0],phone.id);p.swap();
  p.join(pad);assert.deepEqual(p.sides,["pad1","p1"]);
});
test("using the keyboard claims just its own half, including through swaps",()=>{
  const p=new SidePicker();p.update("keys:wasd",axis(1));p.update("keys:wasd",NEUTRAL());
  p.swap();p.start();p.join(phone);p.join(pad);
  assert.deepEqual(p.sides,["p1","keys:wasd"]);assert.equal(p.isOpen(1),false);
});
test("an explicitly selected keyboard keeps the side during play",()=>{
  const p=new SidePicker();p.choose(1,"keys:arrows");p.start();
  p.join(phone);p.join(pad);assert.deepEqual(p.sides,["p1","keys:arrows"]);
});

import {readFileSync, existsSync} from "node:fs";
import {GAME_LIST,createGame} from "../examples/games/index.mjs";
import {SDK_VERSION} from "../src/protocol.mjs";
import "../adapters/node-host.mjs";
test("every game in the gallery has runnable logic and an image",()=>{
  assert.equal(GAME_LIST.length,13);
  for(const game of GAME_LIST){
    const players=Array.from({length:game.minPlayers},(_,i)=>({id:'p'+i,name:'Player '+i}));
    assert.ok(createGame(game.id,players,1).state);
    const id=game.id==="rally-court"?"tennis":game.id;
    assert.ok(existsSync("docs/images/"+id+"-640.webp"),id);
  }
});
test("Unity and web starters use the same SDK and the first scene is playable",()=>{
  const read=p=>readFileSync("unity/PuckDuel/"+p,"utf8");
  const pinned=JSON.parse(readFileSync("sdk-lock.json","utf8")).version;
  assert.equal(SDK_VERSION,pinned);
  assert.equal(JSON.parse(read("Packages/plus.controller.input/package.json")).version,pinned);
  const version=read("ProjectSettings/ProjectSettings.asset").match(/^  bundleVersion: (\d+\.\d+\.\d+)$/m)[1];
  assert.ok(read("Assets/PuckDuel/PuckDuel.cs").includes('const string SampleVersion = "'+version+'"'));
  assert.ok(read("README.md").includes("v"+version));
  const home=readFileSync("README.md","utf8");
  for (const kind of ["mac-arm64","unity"]) assert.ok(home.includes("puck-duel-"+version+"-"+kind+".zip"));
  const rtc=JSON.parse(read("Packages/manifest.json")).dependencies["com.unity.webrtc"];
  assert.equal(rtc,"3.0.0");
  assert.equal(JSON.parse(read("Packages/packages-lock.json")).dependencies["com.unity.webrtc"].version,rtc);
  assert.match(read("Assets/PuckDuel/PuckDuel.cs"),/EnablePeerInput\s*=\s*true/);
  for (const file of ["ControllerPlusInput.cs","ControllerPlusPeers.cs","WebRTC/UnityPeer.cs","WebRTC/ControllerPlus.WebRTC.asmdef"]) {
    assert.equal(read("Packages/plus.controller.input/Runtime/"+file),
      readFileSync("integrations/unity/Runtime/"+file,"utf8"),"Refresh embedded "+file);
  }
  const scene="Assets/PuckDuel/PuckDuel.unity";
  const guid=read(scene+".meta").match(/guid: (\w+)/)[1];
  assert.ok(read("ProjectSettings/EditorBuildSettings.asset").includes("path: "+scene+"\n    guid: "+guid));
  assert.ok(read(scene).includes("PuckDuel"));
  assert.equal(read("Assets/PuckDuel/PuckDuel.cs"),read("Packages/plus.controller.input/Samples~/PuckDuel/PuckDuel.cs"));
});

test("a waiting player cannot start or steal either seat",()=>{
 const p=new SidePicker();p.join(phone);p.join(pad);p.join({id:"standby",name:"Other pad",source:"gamepad"});
 const button=NEUTRAL();button.buttons[0]=1;
 p.update("standby",button);assert.deepEqual(p.sides,["p1","pad1"]);assert.equal(p.playing,false);
 for(let n=0;n<8;n++){p.cycle(1);assert.equal(p.sides[0],"p1");assert.ok(!p.optionsFor(1).some(d=>d.id==="p1"));}
});

import { resolve, dirname } from "node:path";
test("the local co-op guide links to playable code, screenshots and the offline checks",()=>{
  for (const file of ["README.md","docs/README.md","docs/local-coop-ux.md","unity/PuckDuel/README.md"]) {
    const source=readFileSync(file,"utf8");
    if (file!=="docs/local-coop-ux.md") assert.match(source,/local-coop-ux\.md/);
    for (const match of source.matchAll(/\]\(([^)]+)\)/g)) {
      const target=match[1].split("#")[0];
      if (!target || target.includes("://"))continue;
      assert.ok(existsSync(resolve(dirname(file),target)),file+" → "+target);
    }
  }
  const guide=readFileSync("docs/local-coop-ux.md","utf8");
  const code=readFileSync("unity/PuckDuel/Assets/PuckDuel/PuckDuel.cs","utf8");
  const recharge=code.match(/Recharge\s*=\s*([0-9.]+)f/);
  assert.ok(recharge && guide.includes(Number(recharge[1])+"-second recharge"));
  const pickerCode=readFileSync("unity/PuckDuel/Packages/plus.controller.input/Runtime/ControllerPlusPicker.cs","utf8");
  assert.match(pickerCode,/GamepadDeadzone/);
  assert.match(code,/GamepadDeadzone\s*=\s*\.04f/);
  assert.ok(guide.includes("4% radial dead zone"));
  for(const name of ["Picker","PickerNavigation","PickerPanel","PickerFeedback"]){
    const file="ControllerPlus"+name+".cs";
    assert.ok(guide.includes(file),file);
    assert.equal(readFileSync("unity/PuckDuel/Packages/plus.controller.input/Runtime/"+file,"utf8"),
      readFileSync("integrations/unity/Runtime/"+file,"utf8"),"Refresh embedded "+file+" with the SDK pin");
  }
});

test("a gear change owns one vibration, and a released pedal cannot drive another frame",async()=>{
  const {EventEmitter}=await import("node:events");
  const {phoneCue,deliverPhoneCues}=await import("../examples/games/common.mjs");
  const car=await import("../examples/games/car-demo.mjs");
  const bus=new EventEmitter(), log=[];
  const driver={id:"1",name:"Driver",connected:true};
  const host={players:new Map([[driver.id,driver]]),on(type,handler){
    bus.on(type,handler);return ()=>bus.off(type,handler);
  },view(){},state(){},stopFeedback(){},playFeedback(_,cue,options){log.push(options.pattern)},rumble(_,effect){log.push(effect.durationMs)}};
  const game=car.create([driver],1),binding=car.connect(host,game,{autoStart:false});
  try {
    phoneCue(game,driver.id,"game.dial",{low:.18,high:.12,durationMs:65});
    deliverPhoneCues(game,host);
    assert.deepEqual(log,[[],65]);
    const gas=NEUTRAL();gas.buttons[7]=1;
    for(const input of [gas,NEUTRAL()])bus.emit("input",{playerId:driver.id,input});
    binding.tick(1/60);
    assert.equal(game.public.vehicle.gas,0);
  } finally {binding.close()}
});
