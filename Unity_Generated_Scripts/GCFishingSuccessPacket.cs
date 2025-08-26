// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCFishingSuccessPacket : IMessage<GCFishingSuccessPacket>
    {
        private static readonly MessageParser<GCFishingSuccessPacket> _parser = new MessageParser<GCFishingSuccessPacket>(() => new GCFishingSuccessPacket());
        
        public static MessageParser<GCFishingSuccessPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCFishingSuccessPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        public GCFishingSuccessPacket Clone() { return new GCFishingSuccessPacket(this); }

        public GCFishingSuccessPacket(GCFishingSuccessPacket other) : this()
        {
            vid_ = other.vid_;
        }

        public override bool Equals(object other) { return Equals(other as GCFishingSuccessPacket); }
        
        public bool Equals(GCFishingSuccessPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCFishingSuccessPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
