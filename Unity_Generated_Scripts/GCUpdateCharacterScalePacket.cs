// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCUpdateCharacterScalePacket : IMessage<GCUpdateCharacterScalePacket>
    {
        private static readonly MessageParser<GCUpdateCharacterScalePacket> _parser = new MessageParser<GCUpdateCharacterScalePacket>(() => new GCUpdateCharacterScalePacket());
        
        public static MessageParser<GCUpdateCharacterScalePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCUpdateCharacterScalePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        private float scale_;
        public float Scale
        {
            get { return scale_; }
            set { scale_ = value; }
        }

        public GCUpdateCharacterScalePacket Clone() { return new GCUpdateCharacterScalePacket(this); }

        public GCUpdateCharacterScalePacket(GCUpdateCharacterScalePacket other) : this()
        {
            vid_ = other.vid_;
            scale_ = other.scale_;
        }

        public override bool Equals(object other) { return Equals(other as GCUpdateCharacterScalePacket); }
        
        public bool Equals(GCUpdateCharacterScalePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCUpdateCharacterScalePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
