export interface Layer06Options { visible: boolean; opacity: number; }
export class Layer06 {
  public constructor(public readonly gl: WebGL2RenderingContext, public options: Layer06Options) {}
  public render(): void { if (!this.options.visible) return; this.gl.enable(this.gl.DEPTH_TEST); }
}
