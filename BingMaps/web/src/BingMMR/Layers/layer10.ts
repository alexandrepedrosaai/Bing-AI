export interface Layer10Options { visible: boolean; opacity: number; }
export class Layer10 {
  public constructor(public readonly gl: WebGL2RenderingContext, public options: Layer10Options) {}
  public render(): void { if (!this.options.visible) return; this.gl.enable(this.gl.DEPTH_TEST); }
}
