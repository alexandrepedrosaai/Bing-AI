export interface Layer19Options { visible: boolean; opacity: number; }
export class Layer19 {
  public constructor(public readonly gl: WebGL2RenderingContext, public options: Layer19Options) {}
  public render(): void { if (!this.options.visible) return; this.gl.enable(this.gl.DEPTH_TEST); }
}
