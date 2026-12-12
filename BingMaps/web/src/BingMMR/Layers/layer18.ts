export interface Layer18Options { visible: boolean; opacity: number; }
export class Layer18 {
  public constructor(public readonly gl: WebGL2RenderingContext, public options: Layer18Options) {}
  public render(): void { if (!this.options.visible) return; this.gl.enable(this.gl.DEPTH_TEST); }
}
