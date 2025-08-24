// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGLocaleUpdateLastUsagePacket : IMessage<GGLocaleUpdateLastUsagePacket>
    {
        private static readonly MessageParser<GGLocaleUpdateLastUsagePacket> _parser = new MessageParser<GGLocaleUpdateLastUsagePacket>(() => new GGLocaleUpdateLastUsagePacket());
        
        public static MessageParser<GGLocaleUpdateLastUsagePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGLocaleUpdateLastUsagePacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString lang_base_;
        public Google.Protobuf.ByteString LangBase
        {
            get { return lang_base_; }
            set { lang_base_ = value; }
        }

        public GGLocaleUpdateLastUsagePacket Clone() { return new GGLocaleUpdateLastUsagePacket(this); }

        public GGLocaleUpdateLastUsagePacket(GGLocaleUpdateLastUsagePacket other) : this()
        {
            lang_base_ = other.lang_base_;
        }

        public override bool Equals(object other) { return Equals(other as GGLocaleUpdateLastUsagePacket); }
        
        public bool Equals(GGLocaleUpdateLastUsagePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGLocaleUpdateLastUsagePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
