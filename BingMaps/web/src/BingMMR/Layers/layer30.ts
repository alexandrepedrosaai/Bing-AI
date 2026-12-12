export interface Layer30Options { visible: boolean; opacity: number; }
export class Layer30 {
  public constructor(public readonly gl: WebGL2RenderingContext, public options: Layer30Options) {}
  public render(): void { if (!this.options.visible) return; this.gl.enable(this.gl.DEPTH_TEST); }
}
